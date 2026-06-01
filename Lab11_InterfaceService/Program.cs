Console.WriteLine("Lab 11 - Interface Service");

// The variable type is the interface. The object is the service implementation.
ITaskService service = new TaskService();

service.AddTask("Read C# notes");
service.AddTask("Practice List<T>");
service.AddTask("Prepare screenshot");

service.MarkDone(2);
service.DeleteTask(3);

foreach (TaskItem task in service.GetAll())
{
    Console.WriteLine($"{task.Id}. {task.Title} - Done: {task.IsDone}");
}

class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

interface ITaskService
{
    void AddTask(string title);
    void MarkDone(int id);
    void DeleteTask(int id);
    List<TaskItem> GetAll();
}

class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new List<TaskItem>();
    private int _nextId = 1;

    public void AddTask(string title)
    {
        TaskItem task = new TaskItem();
        task.Id = _nextId;
        task.Title = title;
        task.IsDone = false;

        _tasks.Add(task);
        _nextId++;
    }

    public void MarkDone(int id)
    {
        foreach (TaskItem task in _tasks)
        {
            if (task.Id == id)
            {
                task.IsDone = true;
            }
        }
    }

    public void DeleteTask(int id)
    {
        TaskItem? taskToDelete = null;

        foreach (TaskItem task in _tasks)
        {
            if (task.Id == id)
            {
                taskToDelete = task;
            }
        }

        if (taskToDelete != null)
        {
            _tasks.Remove(taskToDelete);
        }
    }

    public List<TaskItem> GetAll()
    {
        return _tasks;
    }
}
