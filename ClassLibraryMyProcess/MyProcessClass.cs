namespace ClassLibraryMyProcess
{
    public class MyProcessClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString()
        {
            return  Name;
        }

        public MyProcessClass()
        {
        }
    }
}
