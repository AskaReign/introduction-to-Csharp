# :scissors:Perform basic string formatting in C#
## Inserting a double-quotation mark inside a literal string
```
> Console.WriteLine("Hello \"World\"");
```
> Hello "World"!

## Display a file path
```
Console.WriteLine("c:\source\repos");
```
> :x: (1,22): error CS1009: Unrecognized escape sequence
```
Console.WriteLine("c:\\source\\repos");
```
> :heavy_check_mark: c:\source\repos
