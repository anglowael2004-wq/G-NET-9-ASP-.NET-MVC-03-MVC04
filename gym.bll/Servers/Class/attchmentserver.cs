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

        public bool delete(string filenname, string FOLDERfname)
        {
            var fullpath=Path.Combine(web.ContentRootPath,filenname,FOLDERfname);
            try
            {
                if (!File.Exists(fullpath)) 
                    return false;
                File.Delete(fullpath);
                return true;

            }
            catch (Exception ex) 
            {
                logger.LogError("file filed deleted");
                return false;
                
            }
        }

        public (Stream stream, string contenttype)? getfile(string filenname, string FOLDERfname)
        {
            if (string.IsNullOrWhiteSpace(filenname) || string.IsNullOrWhiteSpace(FOLDERfname)) return null;
            var fullpath = Path.Combine(web.ContentRootPath, filenname, FOLDERfname);
            if (!File.Exists(fullpath)) return null;
            var streamS= new FileStream(fullpath,FileMode.Open,FileAccess.Read);
            var EXTUsion=Path.GetExtension(fullpath).ToLower();
            var contenttype = EXTUsion switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            
            return (streamS, contenttype);
        }

        public async Task<string?> Uploadasan(Stream filmstream, string filmname, string folderfilm, CancellationToken ct)
        {
            if (filmstream == null || !filmstream.CanRead) return null;
            if (filmstream.Length == 0) return null;
            if (filmstream.Length > _maxFileSize)
            {
                logger.LogError($"file rejected:toolarge{filmstream.Length}");
                return null;
            }
            var extenstion = Path.GetExtension(filmname);
            if(string.IsNullOrEmpty(extenstion)||! _allowedExtensions.Contains(extenstion)) 
                {
                logger.LogError($"file rejected:this extenstion not allwoed");
                return null;
                 }

            var uploadfoled=Path.Combine(web.ContentRootPath,folderfilm);
            Directory.CreateDirectory(uploadfoled);
            var storedfolder = $"{Guid.NewGuid()}{filmname}";
            try
            {
              var filepath= Path.Combine(uploadfoled, storedfolder);
           using var fs=new FileStream(filepath, FileMode.Create,FileAccess.Write);
            await filmstream.CopyToAsync(fs,ct);
            return storedfolder;
            }
            catch (Exception ex)
            {
                logger.LogError(ex,$"filed to upload");
                return null;
            }
          
        }

        }
    }

