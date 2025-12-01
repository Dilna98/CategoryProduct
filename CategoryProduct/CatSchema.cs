using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CategoryProduct
{
    public class CatSchema
    {
        int _CID;
        string _CNAME;


        public int CID
        {
            get
            {
                return _CID;
            }
            set
            {
                _CID = value;
            }
        }
        public string CNAME
        {
            get
            {
                return _CNAME;
            }
            set
            {
                _CNAME = value;
            }
        }
    }
}