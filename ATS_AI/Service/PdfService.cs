using ATS_AI.Abstract;
using ATS_AI.DTOs;
using System.Text;
using UglyToad.PdfPig;

namespace ATS_AI.Service
{
    public class PdfService : IPdfService
    {

        public Task<ResponsePdfDto> ExtractFromPdf(string filepath)
        {
            var result = new ResponsePdfDto();
            var sb = new StringBuilder();
            try
            {


                using (var text = PdfDocument.Open(filepath))
                {
                    foreach (var item in text.GetPages())
                    {
                        sb.Append(item.Text);
                        sb.Append(" ");



                    }
                    result.Text = sb.ToString().Trim();
                    result.IsSuccess = true;
                }


            }
            catch (Exception ex)
            {

                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;


            }
            return Task.FromResult(result);
        }
    }
}
