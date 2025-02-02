# :scissors:Perform basic string formatting in C#

## :one: Inserting a double-quotation mark inside a literal string
```
> Console.WriteLine("Hello \"World\"");
```
> Hello "World"!
<br/>

## :two: Display a file path

```
Console.WriteLine("c:\source\repos");
```
> :x: (1,22): error CS1009: Unrecognized escape sequence
```
Console.WriteLine("c:\\source\\repos");
```
> :heavy_check_mark: c:\source\repos
<br/>

## :three: Verbatim string literal
**To create a verbatim string, use the @ directive before the literal string.**
```
> Console.WriteLine(@"    c:\source\repos    
>    |    (this is where your code goes)");
```
> <pre>    c:\source\repos 
>   |   (this is where your code goes) </pre>
