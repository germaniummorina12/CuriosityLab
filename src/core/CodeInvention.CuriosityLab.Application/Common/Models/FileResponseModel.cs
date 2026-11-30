namespace CodeInvention.CuriosityLab.Application.Common.Models
{
    public class FileResponseModel
    {
        public string OriginalFileName { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public byte[] File { get; set; }
    }
}
