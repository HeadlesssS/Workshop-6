public class Program
{
    public void Main()
    {
        Discounts disc = new Discounts();

        disc.CalculateFinalPrice(1000, disc.FestivalDiscount );

        disc.CalculateFinalPrice(100, disc.FestivalDiscount );

        disc.CalculateFinalPrice(1999, disc.NoDiscount);

        disc.CalculateFinalPrice(2000, price => price * 0.7);


    }
    

}