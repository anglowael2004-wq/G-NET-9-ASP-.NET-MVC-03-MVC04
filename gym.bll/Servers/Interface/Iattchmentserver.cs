using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Interface
{
    public  interface Iattchmentserver
    {
        Task <string?>  Uploadasan(Stream filmstream, string filmname, string folderfilm, CancellationToken ct);
        bool delete(string filenname,string FOLDERfname);
        (Stream stream, string contenttype)? getfile(string filenname, string FOLDERfname);
    }
}
