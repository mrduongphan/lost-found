using System.Diagnostics;

public static class RandomData 
{
    //Item rate
    public static int ItemUnder100Rate;
    public static int ItemUnder150Rate;
    public static int ItemUnder200Rate;
    public static int ItemUnder250Rate;
    public static int ItemUnder300Rate;
    public static int ItemOver300Rate;
    //order time rate
    public static int OrderUnder5Rate;
    public static int OrderUnder10Rate;
    public static int OrderUnder15Rate;
    //order number
    public static int OrderNumber1Rate;
    public static int OrderNumber2Rate;
    public static int OrderNumber3Rate;
    public static void SetItemRate()
    {
        int Day = PlayerData.Day;
        switch (Day)
        {
            case 1:
                ItemUnder100Rate = 80;
                ItemUnder150Rate = 20;
                //------------------
                OrderUnder15Rate = 100;
                //------------------
                OrderNumber1Rate = 100;
                break;
            case 2:
                ItemUnder100Rate = 60;
                ItemUnder150Rate = 20;
                ItemUnder200Rate = 20;
                //------------------
                OrderUnder15Rate = 60;
                OrderUnder10Rate = 40;
                //------------------
                OrderNumber1Rate = 60;
                OrderNumber2Rate = 40;
                break;
            case 3:
                ItemUnder100Rate = 60;
                ItemUnder150Rate = 15;
                ItemUnder200Rate = 25;
                //------------------
                OrderUnder15Rate = 50;
                OrderUnder10Rate = 50;
                //------------------
                OrderNumber1Rate = 50;
                OrderNumber2Rate = 50;
                break;
            case 4:
                ItemUnder100Rate = 60;
                ItemUnder150Rate = 15;
                ItemUnder200Rate = 15;
                ItemUnder250Rate = 10;
                //------------------
                OrderUnder15Rate = 30;
                OrderUnder10Rate = 40;
                OrderUnder5Rate = 30;
                
                //------------------
                OrderNumber1Rate = 30;
                OrderNumber2Rate = 40;
                OrderNumber3Rate = 30;
                break;
            case 5:
                ItemUnder100Rate = 50;
                ItemUnder150Rate = 15;
                ItemUnder200Rate = 15;
                ItemUnder250Rate = 15;
                ItemUnder300Rate = 5;
                //------------------

                if (GameManager.Instance.gameMode == GameMode.Normal)
                {
                    OrderUnder15Rate = 10;
                    OrderUnder10Rate = 50;
                    OrderUnder5Rate = 40;
                    //------------------
                    OrderNumber1Rate = 20;
                    OrderNumber2Rate = 40;
                    OrderNumber3Rate = 40;
                }
                else
                {
                    OrderUnder15Rate = 20;
                    OrderUnder10Rate = 40;
                    OrderUnder5Rate = 40;
                    //------------------
                    OrderNumber1Rate = 30;
                    OrderNumber2Rate = 30;
                    OrderNumber3Rate = 40;
                }
                break;
            case >= 6:
                ItemUnder100Rate = 35;
                ItemUnder150Rate = 15;
                ItemUnder200Rate = 10;
                ItemUnder250Rate = 10;
                ItemUnder300Rate = 15;
                ItemOver300Rate = 15;
                //------------------
                if (GameManager.Instance.gameMode == GameMode.Normal)
                {
                    OrderUnder15Rate = 10;
                    OrderUnder10Rate = 30;
                    OrderUnder5Rate = 60;
                    //------------------
                    OrderNumber1Rate = 10;
                    OrderNumber2Rate = 40;
                    OrderNumber3Rate = 50;
                }
                else
                {
                    OrderUnder15Rate = 10;
                    OrderUnder10Rate = 40;
                    OrderUnder5Rate = 50;
                    //------------------
                    OrderNumber1Rate = 10;
                    OrderNumber2Rate = 50;
                    OrderNumber3Rate = 40;
                }
                break;
            default:
                break;
        }
    
    }
}
