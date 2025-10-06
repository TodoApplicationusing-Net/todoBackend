namespace WebApplication1.Models.Dto
{
    public class TodoUpdateDto
    {

        public string Title { get; set; }
        public bool IsComplete { get; set; }    = false;
    }
}
