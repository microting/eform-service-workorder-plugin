// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Messages
{
    public class eFormCompleted
    {
        public int MicrotingId { get; protected set; }
        public int CheckId { get; protected set; }
        public int CheckUId { get; protected set; }
        public int SiteId { get; protected set; }

        public eFormCompleted(int microtingId, int checkId, int checkUId, int siteId)
        {
            MicrotingId = microtingId;
            CheckId = checkId;
            CheckUId = checkUId;
            SiteId = siteId;
        }
    }
}
