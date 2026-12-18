using FirstTests.Core;

namespace FirstTests.Tests;

/// <summary>
/// Y1 - Test dau tien: mo FPoly Cinema va kiem tra tieu de.
/// Viec mo trinh duyet va vao BaseUrl do BaseTest lam (doc tu appsettings.json).
/// </summary>
[TestFixture, Category("Smoke")]
public class FirstTest : BaseTest
{
    [Test]
    public void MoTrangChu_TieuDeLaFPolyCinema()
    {
        string title = driver.Title;
        thucTe = $"Tiêu đề: {title}";
        TestContext.Out.WriteLine($"Tieu de trang: {title}");

        Assert.That(title, Is.EqualTo("Trang chủ · FPoly Cinema cotinhsai"));
    }
}
