namespace AwsSdk.Repository.Interface;

public interface IAwsS3Service
{
    Task UploadFileAsync(IFormFile file, string keyName);

    string GeneratePreSignedURL(string keyName, double durationInHours = 1);
}
