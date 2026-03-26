namespace TetPee.Service.Base;

public class Response
{
    public class Page <Tkey>
    {
        public List<Tkey> Items { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
    }
}