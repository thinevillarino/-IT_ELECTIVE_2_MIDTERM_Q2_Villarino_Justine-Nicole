using Microsoft.AspNetCore.Mvc;
using PlaylistApp.Data;
using PlaylistApp.Filters;
using PlaylistApp.Models.DTOs;
using PlaylistApp.Models.Entities;

namespace PlaylistApp.Controllers
{
    [AuthorizeSession]
    public class PlaylistController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Username = HttpContext.Session.GetString("UserSession");
            return View(MockDatabase.Playlists);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var dto = new CreatePlaylistDto();
            dto.Videos.Add(new CreateVideoDto());

            return View(dto);
        }

        [HttpPost]
        public IActionResult AddVideoRow(CreatePlaylistDto dto)
        {
            dto.Videos.Add(new CreateVideoDto());
            ModelState.Clear();
            return View("Create", dto);
        }

        [HttpPost]
        public IActionResult RemoveVideoRow(CreatePlaylistDto dto, int index)
        {
            if (index >= 0 && index < dto.Videos.Count)
            {
                dto.Videos.RemoveAt(index);
            }

            ModelState.Clear();
            return View("Create", dto);
        }

        [HttpPost]
        public IActionResult Save(CreatePlaylistDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", dto);
            }

            Playlist playlist = new Playlist();

            playlist.Title = dto.Title;
            playlist.CreatorName = HttpContext.Session.GetString("UserSession") ?? "Anonymous";

            foreach (var video in dto.Videos)
            {
                if (!string.IsNullOrWhiteSpace(video.YouTubeUrl))
                {
                    playlist.Videos.Add(new VideoItem
                    {
                        YouTubeUrl = video.YouTubeUrl,
                        TrackNote = video.TrackNote
                    });
                }
            }

            MockDatabase.Playlists.Add(playlist);

            return RedirectToAction("Index");
        }
    }
}