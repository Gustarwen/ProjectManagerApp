using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.ViewModels;
using ProjectManager.Views.Windows;
using versionSystem;
using Task = System.Threading.Tasks.Task;

namespace ProjectManager.Views;

public partial class CanvasNodesView : UserControl
{

    private bool _pan= false;
    public static CanvasNodesView item;
    private Point start;

    public Action Update;
// Přidej tyto 3 proměnné pro držení přesného stavu transformace:
//Aktualni problemy. Za 1.: nefunguje oznaceni roota.
//                   Za 2.: nefunguje pri prehozeni projektu oznaceni jakehokoliv tasku
    private double currentZoom = 1.0;
    private double offsetX;
    private double offsetY;
    private double startOffsetX;
    private double startOffsetY;

    private double x;
    private double y;
    private double linex;
    private double liney;
    private Ellipse template;
    private List<task> mapaobjects;
    private List<ProjectData> currentData = new List<ProjectData>();
    private CanvasNodesViewModel viewModel;
    private Matrix originalMatrix = new Matrix();
    public List<MainProjectData> Roots = new();
    public List<MainProjectData> Joined;


    
    private int _addPositionToNodes(ProjectData firstData, double vrstva)
    {
        firstData.Y = vrstva;
        if (firstData.Childerns.Count == 0 &&
            firstData.JoindedProject.Count == 0)
        {
            return 500;
        }
        List<int> thedata = new List<int>();
        int sum = 0;
        for (int i = 0; i < firstData.Childerns.Count; i++)

        {
            thedata.Add(_addPositionToNodes(firstData.Childerns[i], vrstva + 250));
            sum += thedata[thedata.Count - 1];

        }

        for (int i = 0; i < firstData.JoindedProject.Count; i++)

        {
            thedata.Add(_addPositionToNodes(firstData.JoindedProject[i], vrstva + 250));
            sum += thedata[thedata.Count - 1];

        }




        int X = -sum / 2;

        var children = firstData.Childerns
            .Cast<ProjectData>()
            .Concat(firstData.JoindedProject)
            .ToList();

        for (int i = 0; i < children.Count; i++)
        {
            children[i].X = X + thedata[i] / 2;
            X += thedata[i];
        }

        return sum;
    }

    private int _addPositionToNodes(MainProjectData firstData, double vrstva)
    {
        firstData.Y = vrstva;

        if (!firstData.rolled)
            return 500;
        if (firstData.rolled)
        {
            firstData.Y = vrstva;
            if (firstData.Childerns.Count == 0 &&
                firstData.JoindedProject.Count == 0)
            {
                return 500;
            }

            List<int> thedata = new List<int>();
            int sum = 0;


            
            for (int i = 0; i < firstData.Childerns.Count; i++)

            {
                thedata.Add(_addPositionToNodes(firstData.Childerns[i], vrstva + 250));
                sum += thedata[thedata.Count - 1];

            }

            for (int i = 0; i < firstData.JoindedProject.Count; i++)

            {
                thedata.Add(_addPositionToNodes(firstData.JoindedProject[i], vrstva + 250));
                sum += thedata[thedata.Count - 1];

            }





            int X = -sum / 2;

            var children = firstData.Childerns
                .Cast<ProjectData>()
                .Concat(firstData.JoindedProject)
                .ToList();

            for (int i = 0; i < children.Count; i++)
            {
                children[i].X = X + thedata[i] / 2;
                X += thedata[i];
            }

            return sum;


        }
        else
        {
            return 500;
        }
    }

    private void _fixPositionToNodes(ProjectData firstData, double X)
    {
        firstData.X = firstData.X + X;
        for (int i = 0; i < firstData.Childerns.Count; i++)
        {
            _fixPositionToNodes(firstData.Childerns[i], firstData.X);
        }

        for (int i = 0; i < firstData.JoindedProject.Count; i++)
        {
            _fixPositionToNodes(firstData.JoindedProject[i], firstData.X);
        }

    }

    private void _fixPositionToNodes(MainProjectData firstData, double X)
    {
        firstData.X = firstData.X + X;
        if (firstData.rolled)
        {
            for (int i = 0; i < firstData.Childerns.Count; i++)
            {
                _fixPositionToNodes(firstData.Childerns[i], firstData.X);
            }

            for (int i = 0; i < firstData.JoindedProject.Count; i++)
            {
                _fixPositionToNodes(firstData.JoindedProject[i], firstData.X);
            }
        }

    }

    private void loadAllNodes(List<ProjectData> allNodes,ProjectData firstData)
    {
        Queue<ProjectData> NodesQueue = new();


        NodesQueue.Enqueue(firstData);
        while (NodesQueue.Count > 0)
        {
            ProjectData currentData = (NodesQueue.Dequeue());
            currentData.JoindedProject.Clear();
            currentData.Childerns.Clear();


            foreach (var child in DataBaseController.Taskrepository.Query().Where(p => p.ParentId == currentData.Id)
                         .Execute().ToList())
            {

                NodesQueue.Enqueue(child);
                currentData.Childerns.Add(child);


            }

            foreach (var special in DataBaseController.ProjectTaskRepository.Query().Where(p=>p.TaskId==currentData.Id).Execute().ToList() )
            {
                MainProjectData joined = new(new ProjectData());
                if (Roots.Where(p => p.Id == special.TaskId2).FirstOrDefault() == null)
                {
                    ProjectData taskToJoin = DataBaseController.Taskrepository.Query()
                        .Where(p => p.Id == special.TaskId2).Execute().FirstOrDefault();
                    if (taskToJoin == null)
                    {
                        return;
                    }

                    joined = new(taskToJoin);

                }
                else
                {
                
                    joined = Roots.Where(p => p.Id == special.TaskId2).FirstOrDefault();}
               
                Roots.Add(joined);
                ProjectData connection = DataBaseController.Taskrepository.Query().Where(p => p.Id == special.TaskId)
                    .Execute().FirstOrDefault();
                if (joined == null||connection == null||joined.ProjectId==connection.ProjectId) return;
                
                                
                
                loadAllNodes(allNodes,joined );
                currentData.JoindedProject.Add(joined);
            }



            allNodes.Add(currentData);

        }

     
    }


public void createMap(ProjectData firstData)
    {
        
        // Vyčištění plátna před novým vykreslením
        MapCanvas.Children.Clear();

        // 1. KROK: Načteme VŠECHNY fi pro daný projekt najednou z DB (obrovské zrychlení)
        List<ProjectData> allNodes=new();
        loadAllNodes(allNodes, firstData);

        //vytazeni z pameti vsech nodes

        


        //Najdeme náš skutečný kořenový uzel uvnitř této sady (abychom pracovali se správnou instancí)
       

        Queue<ProjectData> queue = new Queue<ProjectData>();
        queue.Enqueue(firstData);

        while (queue.Count > 0)
        {
            double oldoffset = offsetX + firstData.X * currentZoom;
            ProjectData current = queue.Dequeue();
            int celkovaSirka = _addPositionToNodes(firstData, 0);


            double startovniX = Math.Max(1000.0, celkovaSirka / 2.0);
            _fixPositionToNodes(firstData, startovniX);
            
            task.tasks.Clear();
            
            _renderNodes(firstData);
            if (MapCanvas.RenderTransform is MatrixTransform matrix)
            {
                matrix.Matrix = new Matrix(currentZoom, 0, 0, currentZoom, oldoffset-firstData.X*currentZoom, offsetY);
                offsetX = oldoffset - firstData.X * currentZoom;

            }
           
        }
    }
private Polyline generateLine(Point a, Point b, Point c, Point d)
    {
        Polyline polyline = new();
        polyline.Points.Add(a);
        
        for (int i = 0; i < 100; i++)
        {
            double t = (double)i/100.0;
            double t2 = t * t;
            double t3 = t2 * t;
            double x = 0.5 * ((2 * b.X) + (-a.X + c.X) * t +
                              (2 * a.X - 5 * b.X + 4 * c.X - d.X) * t2 +
                              (-a.X + 3 * b.X - 3 * c.X + d.X) * t3);

            double y = 0.5 * ((2 * b.Y) + (-a.Y + c.Y) * t +
                              (2 * a.Y - 5 * b.Y + 4 * c.Y - d.Y) * t2 +
                              (-a.Y + 3 * b.Y - 3 * c.Y + d.Y) * t3);

            polyline.Points.Add(new Point(x, y));
            
        }
        polyline.Points.Add(d);
        return polyline;
    }
private void renderSpecialNode(MainProjectData node)
    {



        task myNode = new task(node);
        switch (node.Type)
        {
            case 'N': if (node.Finished == true)
                {
                    myNode = new Finished(node);
                }
                else
                {
                    myNode = new task(node);
                }

                break;
            case 'I': myNode = new Issue(node); break;
            case 'M': myNode = new milestone(node); break;
        }
        if (node.rolled)
        {
            foreach (var normal in node.Childerns)
            {
                int ooX = 0;
                int ooY = 10;
                
                Polyline line = generateLine(new Point(node.X+node.NodeWidth/2,node.Y + node.NodeHeight/2), new(node.X+ooX+node.NodeWidth/2,node.Y+ooY+node.NodeHeight/2), new(normal.X - ooX + normal.NodeWidth/2,normal.Y-ooY + normal.NodeHeight/2), new(normal.X + normal.NodeWidth/2,normal.Y + normal.NodeHeight/2));
                line.ZIndex = -1;
                line.Bind(Line.StrokeProperty, new DynamicResourceExtension("redfour"));


                MapCanvas.Children.Add(line);
                _renderNodes(normal);
            }

            foreach (var special in node.JoindedProject)
            {
                int ooX = 0;
                int ooY = 10;
                Polyline line = generateLine(new Point(node.X+node.NodeWidth/2,node.Y + node.NodeHeight/2), new(node.X+ooX+node.NodeWidth/2,node.Y+ooY+node.NodeHeight/2), new(special.X - ooX + node.NodeWidth/2,special.Y-ooY + node.NodeHeight/2), new(special.X + special.NodeWidth/2,special.Y + special.NodeHeight/2));
                line.ZIndex = -1;
                line.Bind(Line.StrokeProperty, new DynamicResourceExtension("redfour"));


                MapCanvas.Children.Add(line);
                renderSpecialNode(special);
            }
        }
        Canvas.SetLeft(myNode, node.X);
        Canvas.SetTop(myNode, node.Y);
        MapCanvas.Children.Add(myNode);


    }
private void _renderNodes(ProjectData node)
{
    
    task tasks = new task(node);
    switch (node.Type)
    {
        case 'N': if (node.Finished == true)
            {
                tasks = new Finished(node);
            }
            else
            {
                tasks = new task(node);
            }

            break;
        case 'I': tasks = new Issue(node); break;
        case 'M': tasks = new milestone(node); break;
    }

    
   
        
             
     
       

        tasks.ConnectButton.Click += (a, v) =>
        {
            Window root = this.FindAncestorOfType<Window>();
            viewModel.showConnectionDialog( root, node);
        };
        tasks.Add.Click += (a, v) =>
        {
            Window root = this.FindAncestorOfType<Window>();
           
            viewModel.showAddDialog((CanvasNodesView)this, root, node);
        };

        tasks.Delete.Click += (a, v) =>
        {
            viewModel.DeleteTask(node);
            onUpdate();
        };
        Canvas.SetLeft(tasks, node.X);
        Canvas.SetTop(tasks, node.Y);
        tasks.Name.Text = node.Name;
        MapCanvas.Children.Add(tasks);
        task.tasks.Add(tasks);
        
        





        foreach (var normal in node.Childerns)
        {
            int ooX = 0;
            int ooY = 100;
                
            Polyline line = generateLine(new Point(node.X+node.NodeWidth/2,node.Y + node.NodeHeight/2), new(node.X+ooX+node.NodeWidth/2,node.Y+ooY+node.NodeHeight/2), new(normal.X - ooX + normal.NodeWidth/2,normal.Y-ooY + normal.NodeHeight/2), new(normal.X + normal.NodeWidth/2,normal.Y + normal.NodeHeight/2));
            line.Bind(Line.StrokeProperty, new DynamicResourceExtension("redfour"));

            line.ZIndex = -1;
            MapCanvas.Children.Add(line);
            _renderNodes(normal);
        }

        foreach (var special in node.JoindedProject)
        {
            int ooX = 0;
            int ooY = 100;
            Polyline line = generateLine(new Point(node.X+node.NodeWidth/2,node.Y + node.NodeHeight/2), new(node.X+ooX+node.NodeWidth/2,node.Y+ooY+node.NodeHeight/2), new(special.X - ooX + node.NodeWidth/2,special.Y-ooY + node.NodeHeight/2), new(special.X + special.NodeWidth/2,special.Y + special.NodeHeight/2));
            line.Bind(Line.StrokeProperty, new DynamicResourceExtension("redfour"));
            line.ZIndex = -1;
            line.Bind(Line.StrokeProperty, new DynamicResourceExtension("redfour"));


            MapCanvas.Children.Add(line);
            renderSpecialNode(special);
        }
    }
    private void OnPointerPressed(object sender, PointerPressedEventArgs e)
    {
        var pointerProperties = e.GetCurrentPoint(Container).Properties;

        if (pointerProperties.IsLeftButtonPressed)
        {
            _pan = true;
            start = e.GetPosition(Container);
        

            startOffsetX = offsetX;
            startOffsetY = offsetY;

            e.Pointer.Capture(Container);
        }
    }
    private void OnPointerMoved(object sender, PointerEventArgs e)
    {
        if (_pan)
        {
            Point current = e.GetPosition(Container);
            
            offsetX = startOffsetX + (current.X - start.X);
            offsetY = startOffsetY + (current.Y - start.Y);

            if (MapCanvas.RenderTransform is MatrixTransform matrixTransform)
            {
                matrixTransform.Matrix = new Matrix(currentZoom, 0, 0, currentZoom, offsetX, offsetY);
            }
        }
        
    }
    private void OnPointerReleased(object sender, PointerReleasedEventArgs e)   
    {
        
        _pan = false;
        e.Pointer.Capture(null);
    }
    private void OnWheelChanged(object sender, PointerWheelEventArgs e)
    {
        e.Handled = true;
        if (MapCanvas.RenderTransform is not MatrixTransform transform)
            return;
        
        Point p = e.GetPosition(Container);

        Matrix m = transform.Matrix;

        double factor = e.Delta.Y > 0 ? 1.1 : 1.0 / 1.1;

        double currentScale = Math.Sqrt(m.M11 * m.M11 + m.M12 * m.M12);
        double newScale = currentScale * factor;

        if (newScale < 0.1 || newScale > 5.0)
            return;
        
        double ratio = factor;

        Matrix zoom = new Matrix(
            ratio, 0,
            0, ratio,
            p.X * (1 - ratio),
            p.Y * (1 - ratio));

        m = m * zoom;
        currentZoom = currentZoom*factor;

        transform.Matrix = m;
        offsetX = m.M31;
        offsetY = m.M32;

    }
    private void InitializeRoots()
    {
        Roots.Clear();
        foreach (var root in DataBaseController.Taskrepository.Query().Where(p => p.ParentId == null || p.ParentId == 0).Execute().ToList())
        {
                
            Roots.Add(new MainProjectData(root));
        }
    }
    public  void onUpdate()
    {
        viewModel.OnUpdateFunction();
    

        if (viewModel.Project == null) return;
        
        
        int finisher = 0;
        int sum = 0;
      
        // 3. Znovu vykreslíme
        MainProjectData projectRootNode;

        foreach (var root in Roots)
        {
            if (root == null)
            {
                Roots.Remove(root);
            }
        }
        



        projectRootNode = Roots.Where(p => p.ProjectId == viewModel.Project.Id).FirstOrDefault();

       

        // 3. Pokud jsme uzel našli, vykreslíme mapu
        if (projectRootNode != null)
        {
            createMap(projectRootNode);
        }
        foreach (task myvar in task.tasks)
        {
            sum++;
            if (myvar.data.Finished)
            {
                finisher++;
            }
        }

        ProgressBar.Value = (double)finisher / sum * 100;
        Progress.Text = ((double)finisher / sum * 100).ToString("0") + "%";
        Update?.Invoke();

    }
    private void ProgressBarAnimation(ProgressBar bar, double value)
    {
        
        while (ProgressBar.Value != value)
        {
            bar.Value -= (bar.Value - value)/2;
            Thread.Sleep(20);
        }
        
    }


    /// public static CanvasNodesView GetInstance
    /// if(item == null)
    ///     item = constructor
    /// return item
 
  
    
    
    public CanvasNodesView()
    {
       
       




        InitializeComponent();
        InitializeRoots();
        
        viewModel = DataContext as CanvasNodesViewModel;
    
        DataContextChanged += (sender, args) =>
        {
           
            viewModel = this.DataContext as CanvasNodesViewModel;

            if (viewModel != null)
            {
                if (viewModel.Project != null)
                {
                    
                  
                    onUpdate();
                    item = this;
                    
                }
            }
        };
      




    }
}