using Amazon.S3.Model;
using AwsSdk.Data;
using AwsSdk.Model.Domain;
using AwsSdk.Model.Dto;
using AwsSdk.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AwsSdk.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext dbContext;
    private readonly IAwsS3Service awsS3Service;

    public UsersController(ApplicationDbContext dbContext, IAwsS3Service awsS3Service)
    {
        this.dbContext = dbContext;
        this.awsS3Service = awsS3Service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromForm] UserDto userDto)
    {
        if (userDto.Imagem == null || userDto.Imagem.Length == 0)
            return BadRequest("Imagem é obrigatoria");


        // Tentando salvar no s3 e gerando uma ImagemUrl para salvar no banco local de User e referenciar a imagem no s3
        var imagemKey = $"{Guid.NewGuid()}_{userDto.Imagem.FileName}";

        // So para o upload, não vai gerar url assinada aqui
        await awsS3Service.UploadFileAsync(userDto.Imagem, imagemKey);

        // Salvar no banco 
        var user = new User
        {
            Nome = userDto.Nome,
            Email = userDto.Email,
            ImagemUrl = imagemKey // pra armazenar so a chave, não a URL completa, vai salver so a key
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return Ok(user);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await dbContext.Users.ToListAsync();

        // Mapear para incluir URL assinada no retorno
        var usersWithSignedUrls = users.Select(u => new
        {
            u.Id,
            u.Nome,
            u.Email,
            ImagemUrl = awsS3Service.GeneratePreSignedURL(u.ImagemUrl) // gera URL assinada aqui
        });

        return Ok(usersWithSignedUrls);
    }
}
