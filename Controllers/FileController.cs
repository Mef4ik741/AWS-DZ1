using Amazon.S3;
using Amazon.S3.Model;
using DzAWS.Context;
using DzAWS.Models;
using DzAWS.Options;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DzAWS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IAmazonS3 amazonS3;
    private readonly IOptions<S3Options> options;
    private readonly FileContext fileContext;
    
    public FileController(IOptions<S3Options> options, IAmazonS3 amazonS3, FileContext fileContext)
    {
        this.options = options;
        this.amazonS3 = amazonS3;
        this.fileContext = fileContext;
    }

    [HttpPost]
    public async Task<ActionResult<string>> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty");
        }

        var key = $"general/folder1/{Guid.NewGuid()}";

        using var stream = file.OpenReadStream();

        var request = new PutObjectRequest
        {
            BucketName = options.Value.Bucket,
            Key = key,
            InputStream = stream,
            ContentType = file.ContentType
        };

        await amazonS3.PutObjectAsync(request);

        var entity = new FileEntity
        {
            FileName = file.FileName,
            S3Key = key,
            ContentType = file.ContentType,
            Size = file.Length,
            CreatedAt = DateTime.UtcNow
        };

        fileContext.Files.Add(entity);
        await fileContext.SaveChangesAsync();

        return Ok(key);
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> DownloadFile(string key)
    {
        var request = new GetObjectRequest
        {
            BucketName = options.Value.Bucket,
            Key = key
        };

        try
        {
            using var response = await amazonS3.GetObjectAsync(request);
            return File(response.ResponseStream, response.Headers.ContentType ?? "application/octet-stream");
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<string>>> ListFiles()
    {
        var prefix = "general/folder1/";

        var request = new ListObjectsV2Request
        {
            BucketName = options.Value.Bucket,
            Prefix = prefix
        };

        var response = await amazonS3.ListObjectsV2Async(request);

        var keys = response.S3Objects
            .Select(o => o.Key)
            .ToList();

        return Ok(keys);
    }

    [HttpPut("{key}")]
    public async Task<IActionResult> UpdateFile(string key, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty");
        }

        using var stream = file.OpenReadStream();

        var request = new PutObjectRequest
        {
            BucketName = options.Value.Bucket,
            Key = key,
            InputStream = stream,
            ContentType = file.ContentType
        };

        await amazonS3.PutObjectAsync(request);

        return NoContent();
    }
    
    [HttpDelete("{key}")]
    public async Task<IActionResult> DeleteFile(string key)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = options.Value.Bucket,
            Key = key
        };

        await amazonS3.DeleteObjectAsync(request);

        return NoContent();
    }
}