namespace Demo.Lib;

public class Widget
{
	public string Name { get; set; } = "";

	public int Resize(int factor) => factor;

	public string Describe() => Name;
}
