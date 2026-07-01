namespace ClassLibraryMyCommand;

public class MyCommandClass
{
    public string NameOfCommand { get; set; } = "";
    public int ProcessId { get; set; }
    public string Path { get; set; } = "";

    public MyCommandClass()
    {
    }

    public MyCommandClass(string nameOfCommand, int processId = 0, string path = "")
    {
        NameOfCommand = nameOfCommand;
        ProcessId = processId;
        Path = path;
    }

    public MyCommandClass(string nameOfCommand, string path)
    {
        NameOfCommand = nameOfCommand;
        ProcessId = 0;
        Path = path;
    }

    public override string ToString()
    {
        return $"NameOfCommand: {NameOfCommand}, ProcessId: {ProcessId}, Path: {Path}";
    }
}