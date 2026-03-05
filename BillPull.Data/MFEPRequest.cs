using System;
using System.Collections.Generic;
using System.Text;

namespace BillPull.Data
{
    public class MFEPRequest
    {
        public Guid Id { get; set; }
        public MFEPMessageHeader MsgHeader { get; set; } = new();
        public MFEPMessageBody MsgBody { get; set; } = new();
    }
}
