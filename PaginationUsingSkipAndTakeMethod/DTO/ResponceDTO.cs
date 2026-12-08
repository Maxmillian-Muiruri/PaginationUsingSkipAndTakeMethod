using PaginationUsingSkipAndTakeMethod.Models;

namespace PaginationUsingSkipAndTakeMethod.DTO
{
    public class ResponceDTO
    {

        public int pages { get; set; }

        public int CurrentPage { get; set; }

        public List<Employee> Employees { get; set; } = new List<Employee>();

    }
}
