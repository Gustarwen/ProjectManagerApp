using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Durable;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Media.Imaging;

namespace ProjectManager.DataTemplates;

//Tasky
[Entity("tasks")]
public partial class ProjectData : ObservableObject
{
    //vytvoří id pro tasky
    [Property("Id", Flags.Integer | Flags.PrimaryKey | Flags.AutoIncrement)]
    public int Id { get; set; }

    [Property("DeadLine")] public DateTimeOffset deadLine { get; set; }

    //kontrola, jestli je task splněný nebo ne
    [property: Property("Finished", Flags.Integer, 1)] [ObservableProperty]
    public bool _finished = false;

    [Property("ProjectId", Flags.Integer)]
    [ForeignKey(typeof(Project), "Id")]
    public int ProjectId { get; set; }

    //hodnota spojující každý Task s jeho rodičem
    [Property("parent_id")]
    [ForeignKey(typeof(ProjectData), "Id")]
    public int? ParentId { get; set; }

    [Property("created")] public DateTime start;

    [Property("type")] public char Type { get; set; }

    //jméno Tasku
    [Property("Name", Flags.String, 64)] public string Name { get; set; } = "Untitled";

    [Property("accept")] public DateTimeOffset accept { get; set; }

    //děti určitého Tasku
    public List<ProjectData> Childerns = new List<ProjectData>();
    public List<MainProjectData> JoindedProject = new();
    public string ProjectName { get; set; }

    public ProjectData()
    {
        ProjectName = DataBaseController.Projectrepositroy.Query().Where(p=>p.Id==ProjectId).Execute().Select(p=>p.Name).FirstOrDefault();
    }

//poloha Tasku pro Canvas
    public double NodeWidth {  set; get; } = 150.0;
    public   double NodeHeight{  set; get; } = 50.0;

    public double X;
    public double Y;
    public double startX;
    public double startY;
    public double endX;
    public double endY;


    
    
   // datum deadLine Tasku
    public DateTimeOffset? Date { get; set; }
   
}

[Entity("tasks")]
public partial class MainProjectData : ProjectData
{
    
    public bool rolled;

    public MainProjectData(ProjectData project)
    {
        this.rolled = true;
        this.Id = project.Id;
        this.Name = project.Name;
        this.Date = project.Date;
        this.Childerns = project.Childerns;
        this.JoindedProject = project.JoindedProject;
        this.ParentId = project.ParentId;
        this.Y = project.Y;
        this.Finished = project.Finished;
        this.X = project.X;
        this.Date = project.Date;
        this.ProjectId = project.ProjectId;
    }
}


[Entity("task_task_relationship")]

public partial class Task_Task()
{

    
    [Property("TaskId1",Flags.PrimaryKey|Flags.Integer)][ForeignKey(typeof(ProjectData), "TaskId")]
    public int TaskId { get; set; }
    [Property("TaskId2",Flags.PrimaryKey|Flags.Integer)][ForeignKey(typeof(ProjectData), "TaskId")]
    public int TaskId2 { get; set; }
    
   
}

//Project
[Entity("projects")]
public partial class Project : ObservableObject
{
    [property:Property("Image", Flags.String)] [ObservableProperty][NotifyPropertyChangedFor(nameof(ProjectBitmap))]
    private string _myImage ="";
    //id pro každý projekt
    [Property("Id", Flags.Integer | Flags.PrimaryKey | Flags.AutoIncrement)]
    public int Id { get; set; }

    [Property("Path", Flags.String)]
    public string ProjectPath { get; set; } = "";
    
    [Property("ProjectRoot",Flags.String)]
    public string GarGunPath { get; set; } = "";
    //hodnota udávající jestli je projekt hotov či nikoliv
    [property: Property("Finished", Flags.Integer, 1)] [ObservableProperty]
    private bool _finished = false;

    //string pro jméno projektu
    [Property("Name", Flags.String)]
    public string Name { get; set; } = "Untitled";
    
    //datum deadline
    public DateTimeOffset? Date { get; set; }

    public List<ProjectData> Tasks = new List<ProjectData>();
    
    public Bitmap? ProjectBitmap
    {
        get
        {
            try
            {
                Console.WriteLine(Directory.GetCurrentDirectory());
            if(string.IsNullOrEmpty(MyImage)||!System.IO.File.Exists(MyImage))
                return new Bitmap(Path.Combine("Images","mainImage.png"));
        
                return new Bitmap(MyImage);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }
    }

}


