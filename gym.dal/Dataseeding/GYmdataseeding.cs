using gym.Pl.Context;
using gym.Pl.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace gym.dal.Dataseeding
{
    public static class GYmdataseeding
    {
        public static async Task seedingasyan(Gymdpcontext gymdpcontext,ILogger logger,string seedfiles)
        {
            try
            {
                if (! await gymdpcontext.Plans.AnyAsync() )
                {
                    var plans =await loaddatafromjson<Plan>(seedfiles, "plans.json");
                    if( plans.Any())
                    {
                        gymdpcontext.Plans.AddRange(plans); 
                       
                        logger.LogInformation($"plans seeding with count ={plans.Count}");

                    }
                    if (gymdpcontext.ChangeTracker.HasChanges())
                        await gymdpcontext.SaveChangesAsync();
                    else
                        logger.LogInformation("plans already seeded");

                    
                }
            }
            catch(Exception ex) 
            {
                logger.LogInformation(ex,"seding faild");
                throw ;
            }
        }
        private static async Task<List<T>> loaddatafromjson<T>(string folderpath,string foldername)
        {
            var filepart = Path.Combine(folderpath, foldername);
            if (File.Exists(filepart)) throw new FileNotFoundException($"seed data file not found:{filepart}");
            var data = await File.ReadAllTextAsync(filepart);
            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<List<T>>(data, option) ?? [];


        }
    }
}
