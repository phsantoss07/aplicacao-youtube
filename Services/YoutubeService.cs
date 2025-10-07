using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Models;
using aplicacao_yotube.Services;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Configuration; // Necessário para IConfiguration

namespace aplicacao_yotube.Services
{
    // A Classe usa 'YoutubeService' (seu padrão)
    public class YoutubeService : IYouTubeService 
    {
         private readonly string _apiKey;

        public YoutubeService(IConfiguration configuration) 
        {
            _apiKey = configuration["GoogleApi:YouTubeApiKey"] 
                ?? throw new Exception("YouTube API Key não configurada.");
        }
        
        public async Task<Video> GetVideoDetailsAsync(string youtubeId)
        {
            var youtubeServiceGoogle = new Google.Apis.YouTube.v3.YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _apiKey,
                ApplicationName = this.GetType().ToString()
            });

            var request = youtubeServiceGoogle.Videos.List("snippet"); 
            request.Id = youtubeId;

            var response = await request.ExecuteAsync();

            var videoItem = response.Items.FirstOrDefault();

            if (videoItem == null)
            {
                return null;
            }

            var video = new Video
            {
                YoutubeId = youtubeId,
                Title = videoItem.Snippet.Title,
                Description = videoItem.Snippet.Description,
                ChannelTitle = videoItem.Snippet.ChannelTitle,

                // Trata a data de publicação, usando DateTimeOffset.MinValue como fallback
                PublishedAt = videoItem.Snippet.PublishedAtDateTimeOffset ?? DateTimeOffset.MinValue,

                // Pega a URL da miniatura de alta qualidade (high) para exibição
                ThumbnailUrl = videoItem.Snippet.Thumbnails.High.Url
            };

            return video;
        }
    }
}