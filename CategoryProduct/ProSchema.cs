using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace CategoryProduct
{
    public class ProSchema
    {
        int _PID;
        string _PNAME;
        int _CID;
    
    public int PID
        {
            get
            {
                return _PID;
            }
            set
            {
                _PID = value;
            }
        }
        public string PNAME
        {
            get
            {
                return _PNAME;
            }
            set
            {
                _PNAME = value;
            }
        }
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
    }
    
    }