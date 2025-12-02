
public delegate int Calculate(int a, int b);

class Main
{

    public int Add(int a, int b) => a + b;


    public int Subtract(int a, int b) => a - b;


    public void DelegateRun()
    {
        Calculate calc;
        calc = Add;
        calc(1, 2);
    }
}


public delegate double DiscountStrategy(double price);

public class Discounts
{
    public double FestivalDiscount(double price) => price-(price * 0.2);

    public double SeasonalDiscount(double price) => price - (price * 0.1);

    public double NoDiscount(double price) => price;

    public void disc()
    {

        DiscountStrategy disc;
        disc = FestivalDiscount;
        disc= SeasonalDiscount;
        disc= NoDiscount;

    }


    public double CalculateFinalPrice(double originalPrice,DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }

}



