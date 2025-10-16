using System;
using System.Collections.Generic;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Diagnostics
{
    public class SessionReport
    {
        public SessionReport(string sessionId, IReadOnlyCollection<SessionReportItem> items, string? selectedItemPath, string? notes)
        {
            SessionId = sessionId;
            Items = items;
            SelectedItemPath = selectedItemPath;
            Notes = notes;
        }

        public string SessionId { get; }

        public IReadOnlyCollection<SessionReportItem> Items { get; }

        public string? SelectedItemPath { get; }

        public string? Notes { get; }
    }

    public class SessionReportItem
    {
        public SessionReportItem(string displayName, string filePath, QueueItemCategory category, DateTime lastModifiedUtc)
        {
            DisplayName = displayName;
            FilePath = filePath;
            Category = category;
            LastModifiedUtc = lastModifiedUtc;
        }

        public string DisplayName { get; }

        public string FilePath { get; }

        public QueueItemCategory Category { get; }

        public DateTime LastModifiedUtc { get; }
    }
}
