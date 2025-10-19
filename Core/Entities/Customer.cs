using backend_01.Core.Category.Model;

namespace backend_01.Core.Customer.Model{
    public class CustomerModel{
        public int id { get; set; }
        public required string AuthOId { get; set; }
        public required string FullName { get; set; }
        
        public required string Email { get; set; }

        public string? ProfilePicture { get; set; }
        
        public string? Address { get; set; }

        public string? PhoneNo { get; set; }
 
        public ICollection<CategoryModel>? preferredCategories { get; set; } 

    }
}