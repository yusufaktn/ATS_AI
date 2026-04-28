using ATS_AI.DTOs;

namespace ATS_AI.Abstract
{
    public interface IPdfService
    {

        public Task<ResponsePdfDto> ExtractFromPdf(string filepath);
    }
}
