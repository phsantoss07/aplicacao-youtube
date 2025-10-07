using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Context;
using aplicacao_yotube.Models;
using aplicacao_yotube.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace aplicacao_yotube.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly YoutubeDbContext _context;
        private readonly IYouTubeService _youtubeService;
        private readonly IMapper _mapper;

        // Injeção de Dependência dos 3 serviços: EF Core, API YouTube e AutoMapper
        public VideoController(YoutubeDbContext context, IYouTubeService youtubeService, IMapper mapper)
        {
            _context = context;
            _youtubeService = youtubeService;
            _mapper = mapper;
        }

        // ROTA: POST api/Video
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PostVideo([FromBody] VideoInputDto videoInputDto)
        {
            if (string.IsNullOrEmpty(videoInputDto.YoutubeId))
            {
                return BadRequest(new { message = "O campo YoutubeId é obrigatório." });
            }

            if (await _context.Videos.AnyAsync(v => v.YoutubeId == videoInputDto.YoutubeId))
            {
                return BadRequest(new { message = "Este vídeo já foi adicionado." });
            }

            var videoEntity = await _youtubeService.GetVideoDetailsAsync(videoInputDto.YoutubeId);

            if (videoEntity == null)
            {
                return NotFound(new { message = "Vídeo não encontrado na API do YouTube." });
            }

            _context.Videos.Add(videoEntity);
            await _context.SaveChangesAsync();

            var videoOutputDto = _mapper.Map<VideoOutputDto>(videoEntity);

            return CreatedAtAction(nameof(GetVideoById), new { id = videoOutputDto.Id }, videoOutputDto);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VideoOutputDto>> GetVideoById(int id)
        {
            var video = await _context.Videos.FindAsync(id);

            if (video == null)
            {
                return NotFound();
            }

            return _mapper.Map<VideoOutputDto>(video);
        }

    }

}
