using System.ComponentModel.DataAnnotations;

namespace Fileuploading.Models
{
    public class FileModel
    {
        [Key]
        public int Id { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
    }
}
