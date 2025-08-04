namespace Todo.Domain.Entities
{
    public class Priority
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<ToDoTask> Tasks { get; set; } = new List<ToDoTask>();
    }
} 