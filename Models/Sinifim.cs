using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace A101_WEB.Models
{
	public class Sinifim
	{
        public List<TBLANASAYFA> anasayfatablom { get; set; }
        public List<TBLYAZI> blogtablom { get; set; }
        public List<TBLHABER> habertablom { get; set; }
        public List<TBLPERSONEL> personeltablom { get; set; }
        public List<TBLYORUM> yorumtablom { get; set; }
        public List<TBLHABERYORUM> haberyorumtablom { get; set; }
        public List<TBLZIYARETYORUM> ziyaretyorumtablom { get; set; }
        public List<TBLYONETIMKURULU> yonetimkurulu { get; set; }
        public List<TBLSUBELER> subeler { get; set; }
        public List<TBLUYELER> uyem { get; set; }
        public List<TBLANASAYFAGALERI> anasayfagalerim { get; set; }
        public List<TBLMENURESIM> menugalerim { get; set; }
    }
}