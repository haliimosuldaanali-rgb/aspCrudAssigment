using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

    public class createModel : PageModel
    {
        private readonly AppDbContext _context;

        public createModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        public string CustomerName { get; set; }

        [BindProperty]
        public string ProductName { get; set; }

        [BindProperty]
        public int Quantity { get; set; }

        [BindProperty]
        public decimal Price { get; set; }

        [BindProperty]
        public DateTime OrderDate { get; set; }

        public IActionResult OnPost()
        {
            var orders = new Orders
            {
                CustomerName = CustomerName,
                ProductName = ProductName,
                Quantity = Quantity,
                Price = Price,
                OrderDate = OrderDate
            };

            _context.Order.Add(orders);
            _context.SaveChanges();

            return RedirectToPage("Indexs");
        }
    }