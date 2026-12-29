using Tasker.FullStack.Models;

namespace Tasker.FullStack.Helpers
{
    public static class ImageHelper
    {
        public static readonly string DefaultProfileImageUrl = "/img/undraw_person.svg";

        public static async Task<ImageUpload> GetImageUploadAsync(IFormFile file)
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            byte[] data = stream.ToArray();

            if (stream.Length > 1 * 1024 * 1024)
            {
                throw new Exception("Image too large.");
            }

            var upload = new ImageUpload
            {
                Id = Guid.NewGuid(),
                Data = data,
                Type = file.ContentType
            };

            return upload;
        }
    }
}
