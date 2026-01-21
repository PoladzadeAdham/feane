namespace feane.ViewModel.FoodViewModel
{
    public class FoodGetVm
    {
        public int Id { get; set; }     
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public double Price { get; set; } 
        public string CategoryName { get; set; } = string.Empty;
    }
}
