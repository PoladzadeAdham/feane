using feane.Models.Common;

namespace feane.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }   
        public ICollection<Food> Burgers { get; set; }        
    }
}
