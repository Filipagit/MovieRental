using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MovieRental.Rental
{
	public class Rental
	{
		[Key]
		public int Id { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;
        public int DaysRented { get; set; }
		public Movie.Movie? Movie { get; set; }

		[ForeignKey("Movie")]
		public int MovieId { get; set; }
        public double Price { get; set; }
        public string PaymentMethod { get; set; } = null!;

        // TODO: we should have a table for the customers
        //public string CustomerName { get; set; }
    }
}
