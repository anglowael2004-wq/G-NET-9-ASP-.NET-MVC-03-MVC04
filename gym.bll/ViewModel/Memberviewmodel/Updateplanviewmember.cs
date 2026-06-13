using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.ViewModel.Memberviewmodel
{
    public class Updateplanviewmember
    {


        public string Name { get; set; } = default;

        [Required(ErrorMessage = "Email Is Required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Description must be  between 5and100 ")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        [Range(1,365,ErrorMessage = "durationdays must be  between 365 days")]
        public int durationdays { get; set; }
        public decimal price { get; set; }
    

    }
}
