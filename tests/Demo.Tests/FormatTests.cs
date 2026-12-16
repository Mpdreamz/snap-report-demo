using System.IO.Compression;
using AwesomeAssertions;
using Nullean.Snapshots;
using Nullean.Snapshots.Images;
using Nullean.Snapshots.Json;
using Nullean.Snapshots.PublicApi;
using Nullean.Snapshots.Yaml;

namespace Demo.Tests;

public class CartTests
{
	[Test]
	public void Serializes() => Cart.ToJson().Should().MatchJsonSnapshot();
}

public class ConfigTests
{
	[Test]
	public void Loads() => Cart.ToYaml().Should().MatchYamlSnapshot();
}

public class ApiTests
{
	[Test]
	public void PublicApi() => typeof(Demo.Lib.Widget).Assembly.Should().MatchApiSnapshot();
}

public class InvoiceTests
{
	[Test]
	public void Renders() => "Invoice 42\nTotal: 41.50 EUR\n".Should().MatchSnapshot();
}

public class BadgeTests
{
	[Test]
	public void Draws() => Badge.Png().Should().MatchImageSnapshot();
}

public static class Cart
{
	public static string ToJson() => """
		{
		  "customer": { "name": "Ada", "tier": "silver" },
		  "lines": [ { "sku": "kb-01", "qty": 1, "price": 29.0 }, { "sku": "ms-02", "qty": 2, "price": 6.5 } ]
		}
		""";

	public static string ToYaml() => """
		service: shop
		replicas: 5
		features:
		  - search
		  - checkout
		""";
}

/// <summary>A small PNG drawn without a library: a colour square on a dark ground.</summary>
public static class Badge
{
	public static byte[] Png(byte r = 255, byte g = 161, byte b = 152)
	{
		const int size = 64;
		var raw = new byte[size * (size * 3 + 1)];
		for (var y = 0; y < size; y++)
		{
			var row = y * (size * 3 + 1);
			for (var x = 0; x < size; x++)
			{
				var inside = x is >= 16 and < 48 && y is >= 16 and < 48;
				raw[row + 1 + x * 3] = inside ? r : (byte)8;
				raw[row + 2 + x * 3] = inside ? g : (byte)9;
				raw[row + 3 + x * 3] = inside ? b : (byte)11;
			}
		}

		using var output = new MemoryStream();
		output.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
		Chunk(output, "IHDR", [0, 0, 0, size, 0, 0, 0, size, 8, 2, 0, 0, 0]);
		using (var z = new MemoryStream())
		{
			using (var deflate = new ZLibStream(z, CompressionLevel.Optimal, true))
				deflate.Write(raw);
			Chunk(output, "IDAT", z.ToArray());
		}

		Chunk(output, "IEND", []);
		return output.ToArray();
	}

	private static void Chunk(Stream s, string type, byte[] data)
	{
		var length = new byte[4];
		System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(length, data.Length);
		s.Write(length);
		var typed = System.Text.Encoding.ASCII.GetBytes(type).Concat(data).ToArray();
		s.Write(typed);
		var crc = new byte[4];
		System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(crc, System.IO.Hashing.Crc32.HashToUInt32(typed));
		s.Write(crc);
	}
}
