using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.PaymentProviders;

namespace MovieRental.Rental
{
	public class RentalFeatures : IRentalFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
        private readonly PayPalProvider _payPalProvider;
        private readonly MbWayProvider _mbWayProvider;
        public RentalFeatures(MovieRentalDbContext movieRentalDb,
            PayPalProvider payPalProvider,
            MbWayProvider mbWayProvider)
		{
			_movieRentalDb = movieRentalDb;
            _payPalProvider = payPalProvider;
            _mbWayProvider = mbWayProvider;
        }

		//TODO: make me async :(
		// meti async tambem no controller
		//A chamada a base de dados é feita sem bloquear a thread
		// enquanto a bd responde a thread é libertada
		public async  Task<Rental> Save(Rental rental)
		{

            bool paymentSuccess;

            switch (rental.PaymentMethod.ToLower())
            {
                case "paypal":
                    paymentSuccess = await _payPalProvider.Pay(rental.Price);
                    break;

                case "mbway":
                    paymentSuccess = await _mbWayProvider.Pay(rental.Price);
                    break;

                default:
                    throw new Exception("Unsupported payment method");
            }

            
            if (!paymentSuccess)
            {
                throw new Exception("Payment failed");
            }

            _movieRentalDb.Rentals.Add(rental);
			await _movieRentalDb.SaveChangesAsync();
			return rental;
		}

        //TODO: finish this method and create an endpoint for it
		//meti asyncrona para evitar o bloqueio de threads
        public async Task<IEnumerable<Rental>> GetRentalsByCustomerNameAsync(string customerName)
        {
            return await _movieRentalDb.Rentals
                .Where(r => r.Customer.Name.Contains(customerName))
                .ToListAsync();
        }


    }
}
