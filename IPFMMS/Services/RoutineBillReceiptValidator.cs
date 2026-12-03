using Microsoft.AspNetCore.Http;
namespace IPFMMS.Services;

public static class RoutineBillReceiptValidator
{
    public const long MaximumBytes=5*1024*1024;

    public static async Task ValidateAsync(IFormFile? file,CancellationToken ct=default)
    {
        if(file==null)return;
        if(file.Length<=0||file.Length>MaximumBytes)
            throw new InvalidOperationException("Receipt must be between 1 byte and 5 MB.");
        var extension=Path.GetExtension(file.FileName).ToLowerInvariant();
        if(extension is not (".jpg" or ".jpeg" or ".png" or ".pdf"))
            throw new InvalidOperationException("Choose a JPG, PNG or PDF receipt.");
        var header=new byte[8];
        using var stream=file.OpenReadStream();
        var count=await stream.ReadAtLeastAsync(header,header.Length,throwOnEndOfStream:false,cancellationToken:ct);
        bool valid=extension switch
        {
            ".jpg" or ".jpeg" => count>=3&&header[0]==0xff&&header[1]==0xd8&&header[2]==0xff,
            ".png" => count==8&&header.SequenceEqual(new byte[]{0x89,0x50,0x4e,0x47,0x0d,0x0a,0x1a,0x0a}),
            ".pdf" => count>=5&&header[0]==0x25&&header[1]==0x50&&header[2]==0x44&&header[3]==0x46&&header[4]==0x2d,
            _ => false
        };
        if(!valid)throw new InvalidOperationException("The receipt content does not match its JPG, PNG or PDF file extension.");
    }
}
