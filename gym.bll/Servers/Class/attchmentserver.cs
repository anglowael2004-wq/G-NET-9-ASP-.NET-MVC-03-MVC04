using gym.bll.Servers.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class attchmentserver : Iattchmentserver
    {
        private readonly ILogger<attchmentserver> logger;
        private readonly IWebHostEnvironment web;
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };

        public attchmentserver(ILogger<attchmentserver> logger,IWebHostEnvironment web)
        {
            this.logger = logger;
            this.web = web;
        }
        public Task<string?> Uploadasan(Stream filmstream, string filmname, string folderfilm, CancellationToken ct)
        {
            if (filmstream == null || !filmstream.CanRead) return null;
            if (filmstream.Length == 0) return null;
            if (filmstream.Length > _maxFileSize)
            {
                logger.LogError($"file rejected:toolarge{filmstream.Length}");
                return null;
            }
            var extenstion = Path.GetExtension(filmname);
            if(string.IsNullOrEmpty(extenstion)||! _allowedExtensions.Contains(extenstion)) )
                {
                logger.LogError($"file rejected:this extenstion not allwoed");
                return null;
            }
            
            var uploadfoled=Path.Combine(web.ContentRootPath,folderfilm);
            Directory.CreateDirectory(uploadfoled);
            var storedfolder = $"{Guid.NewGuid()}{filmname}";
            var filepath= Path.Combine(uploadfoled, storedfolder);
        }

        }
    }

