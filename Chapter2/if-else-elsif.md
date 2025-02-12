## 🎲 Complete a challenge activity to apply business rules
```C#
Random random = new Random();
int daysUntilExpiration = random.Next(1, 7);
// int discountPercentage = 0;

if(daysUntilExpiration <= 10){
    if(daysUntilExpiration == 0){
        Console.WriteLine("Your subscription has expired.");
    }
    else if(daysUntilExpiration == 1){
        Console.WriteLine(@"Your subscription expires within a day!
Renew now and save 20%!");
    }
    else if (daysUntilExpiration <= 5){
        Console.WriteLine($@"Your subscription expires in {daysUntilExpiration} days.
Renew now and save 10%!");
    }
    else{
        Console.WriteLine("Your subscription will expire soon. Renew now!");
    }
}
```
### 🟢 Instead of using the verbatim string literal (@) we can write the code as follows and use Environment.NewLine:
```C#
Random random = new Random();
int daysUntilExpiration = random.Next(1, 7);
// int discountPercentage = 0;

if(daysUntilExpiration <= 10){
    if(daysUntilExpiration == 0){
        Console.WriteLine("Your subscription has expired.");
    }
    else if(daysUntilExpiration == 1){
        Console.WriteLine($"Your subscription expires within a day!{Environment.NewLine}Renew now and save 20%!");
    }
    else if (daysUntilExpiration <= 5){
        Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days.{Environment.NewLine}Renew now and save 10%!");
    }
    else{
        Console.WriteLine("Your subscription will expire soon. Renew now!");
    }
}
```
