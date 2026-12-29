using System.Globalization;
using System.Text;
using LankaLoan.Domain;
namespace LankaLoan.Application;
public static class Exports
{
    static string N(decimal d)=>d.ToString("0.00",CultureInfo.InvariantCulture);
    public static byte[] Csv(LoanResult result)
    {
        var b=new StringBuilder("Month,Annual rate (%),Payment (LKR),Principal (LKR),Interest (LKR),Extra (LKR),Balance (LKR)\r\n");
        foreach(var r in result.Schedule) b.AppendLine(string.Join(",",r.Month,N(r.Rate),N(r.Payment),N(r.Principal),N(r.Interest),N(r.Extra),N(r.Balance)));
        return Encoding.UTF8.GetBytes(b.ToString());
    }
    // Self-contained, multipage PDF with standard Courier; English report.
    public static byte[] Pdf(LoanResult r)
    {
        var lines=new List<string>{"LANKALOAN | Repayment estimate (LKR)", "Illustrative schedule - confirm terms and fees with lender.",
            $"Principal: {N(r.Principal)}   Interest: {N(r.TotalInterest)}",
            $"Fees: {N(r.Fees)}   Total repaid incl. fees: {N(r.TotalPaid)}",
            $"Months: {r.PayoffMonths}   Net savings: {N(r.NetSaved)}", "",
            "Month     Rate         Payment        Interest         Balance"};
        lines.AddRange(r.Schedule.Select(x=>$"{x.Month,5} {N(x.Rate),8} {N(x.Payment),15} {N(x.Interest),15} {N(x.Balance),15}"));
        var pages=lines.Chunk(46).ToList();
        var objects=new List<string>{"<< /Type /Catalog /Pages 2 0 R >>","", "<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>"};
        var kids=new List<string>();
        foreach(var page in pages)
        {
            int id=objects.Count+1; kids.Add(id+" 0 R");
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {id+1} 0 R >>");
            string stream="BT /F1 9 Tf 40 800 Td 16 TL "+string.Join(" T* ",page.Select(s=>"("+s.Replace("\\","\\\\").Replace("(","\\(").Replace(")","\\)") + ") Tj"))+" ET";
            objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(stream)} >>\nstream\n{stream}\nendstream");
        }
        objects[1]=$"<< /Type /Pages /Count {pages.Count} /Kids [{string.Join(" ",kids)}] >>";
        var b=new StringBuilder("%PDF-1.4\n");var offsets=new List<int>{0};
        for(int i=0;i<objects.Count;i++){offsets.Add(b.Length);b.Append($"{i+1} 0 obj\n{objects[i]}\nendobj\n");}
        int start=b.Length;b.Append($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");
        foreach(int o in offsets.Skip(1))b.Append($"{o:0000000000} 00000 n \n");
        b.Append($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{start}\n%%EOF\n");
        return Encoding.ASCII.GetBytes(b.ToString());
    }
}
