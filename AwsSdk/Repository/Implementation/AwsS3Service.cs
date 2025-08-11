using Amazon.S3;
using Amazon.S3.Transfer;
using AwsSdk.Repository.Interface;

namespace AwsSdk.Repository.Implementation;

public class AwsS3Service : IAwsS3Service
{
    private readonly IAmazonS3 s3Client;
    private readonly string bucketName = "testeawsnapratica";

    public AwsS3Service(IAmazonS3 s3Client)
    {
        this.s3Client = s3Client;
    }

    public async Task UploadFileAsync(IFormFile file, string keyName)
    {
        var fileTransferUtility = new TransferUtility(s3Client);

        using (var stream = file.OpenReadStream())
        {
            var request = new TransferUtilityUploadRequest
            {
                InputStream = stream,
                Key = keyName,
                BucketName = bucketName,
                ContentType = file.ContentType
            };

            await fileTransferUtility.UploadAsync(request);
        }
    }

    public string GeneratePreSignedURL(string keyName, double durationInHours = 1)
    {
        var urlRequest = new Amazon.S3.Model.GetPreSignedUrlRequest
        {
            BucketName = bucketName,
            Key = keyName,
            Expires = DateTime.UtcNow.AddHours(durationInHours)
        };

        return s3Client.GetPreSignedURL(urlRequest);
    }
}
