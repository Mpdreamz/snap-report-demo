using AwesomeAssertions;
using Nullean.Snapshots;

namespace Demo.Tests;

public class GreetingTests
{
	[Test]
	public void Renders() => Greeting.Render("Kibana").Should().MatchSnapshot();
}

public static class Greeting
{
	public static string Render(string name) => $"Hi, {name}!\nWelcome to the demo, enjoy.\n";
}
