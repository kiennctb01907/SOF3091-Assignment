using FirstTests.Utilities;

namespace FirstTests;

/// <summary>
/// NUnit tu goi ham nay MOT lan sau khi tat ca test chay xong (ke ca khi co ca rot),
/// nen chay bang dotnet test hay Test Explorer deu tu xuat file Excel.
/// </summary>
[SetUpFixture]
public class XuatBaoCao
{
    [OneTimeTearDown]
    public void XuatExcel()
    {
        string? file = BaoCaoExcel.Xuat();
        if (file != null) TestContext.Progress.WriteLine($"DA XUAT BAO CAO EXCEL: {file}");
    }
}
