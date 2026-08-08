using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Implementations
{
    public class CaseInfoRepository : ICaseInfoRepository
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;
        private static readonly Dictionary<string, int> DistrictMapping = new()
        {
            { "Karachi (South)", 2 },
            { "Karachi(West)", 3 },
            { "Karachi (East)", 4 },
            { "Karachi (Central)", 5 },
            { "Karachi (Malir)", 6 },
            { "Hyderabad", 7 },
            { "Thatta", 8 },
            { "Badin", 9 },
            { "Dadu", 10 },
            { "Jamshoro @ Kotri", 90 },
            { "Tharparkar @ Mithi", 11 },
            { "Mirpurkhas", 12 },
            { "Umerkot", 93 },
            { "Sanghar", 13 },
            { "Naushahro Feroze", 14 },
            { "Shaheed Benazirabad", 15 },
            { "Sukkur", 16 },
            { "Khairpur", 17 },
            { "Ghotki", 18 },
            { "Larkana", 19 },
            { "KAMBER-SHAHDADKOT @ KAMBER", 92 },
            { "Shikarpur", 20 },
            { "Jacobabad", 21 },
            { "Kashmore @ Kandhkot", 91 },
            { "Tando Allahyar", 221 },
            { "Tando Muhammad Khan", 220 },
            { "Matiari", 222 },
            { "Sujawal", 231 }
        };

        public CaseInfoRepository(AppDbContext context)
        {
            _context = context;
            _httpClient = new HttpClient();
        }

        private static caseInfoDTO MapToDto(CaseInfo c) => new caseInfoDTO
        {
            Id = c.Id,
            CaseId = c.CaseId,
            CaseType = c.CaseType,
            Date = c.Date,
            UserId = c.UserId,
            LawyerId = c.LawyerId,
            SubmissionMethod = c.SubmissionMethod,
            File_Location = c.File_Location,
            File_Path = c.File_Path,
            Appointment_Type = c.Appointment_Type,
            AppointmentDate = c.AppointmentDate,
            Status = c.Status,
            CaseNumber = c.CaseNumber,
            Court = c.Court,
            ScheduleStatus = c.ScheduleStatus,
            NextHearing = c.NextHearing,
            Under_Section = c.Under_Section,
            Advocate = c.Advocate,
            Advocate2 = c.Advocate2,
            CreatedBy = c.CreatedBy,
            CreatedOn = c.CreatedOn,
            UpdatedBy = c.UpdatedBy,
            UpdatedOn = c.UpdatedOn
        };

        public async Task<PagedResult<caseInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.CaseInfos.AsNoTracking();
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToDto(c))
                .ToListAsync();

            return new PagedResult<caseInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<caseInfoDTO?> GetByIdAsync(int id)
        {
            var c = await _context.CaseInfos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return c == null ? null : MapToDto(c);
        }

        public async Task<caseInfoListDTO?> GetByIdWithDetailsAsync(int id)
        {
            var query = from c in _context.CaseInfos.AsNoTracking()
                        join u in _context.Users on c.UserId equals u.Id into userGroup
                        from u in userGroup.DefaultIfEmpty()
                        join l in _context.LawyerInfos on c.LawyerId equals l.Id into lawyerGroup
                        from l in lawyerGroup.DefaultIfEmpty()
                        where c.Id == id
                        select new caseInfoListDTO
                        {
                            Id = c.Id,
                            CaseId = c.CaseId,
                            Date = c.Date,
                            UserId = c.UserId,
                            UserName = u != null ? u.FullName : null,
                            LawyerId = c.LawyerId,
                            LawyerName = l != null ? (l.FirstName + " " + l.LastName) : null,
                            CaseNumber = c.CaseNumber,
                            CourtName = c.Court,
                            Status = c.Status,
                            HearingDate = c.NextHearing,
                            ScheduleStatus = c.ScheduleStatus,
                            Under_Section = c.Under_Section,
                            Advocate = c.Advocate,
                            Advocate2 = c.Advocate2,
                            Action = c.Status.ToString()
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<PagedResult<caseInfoDTO>> GetByUserIdAsync(int userId, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.CaseInfos.AsNoTracking().Where(c => c.UserId == userId);
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToDto(c))
                .ToListAsync();

            return new PagedResult<caseInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<caseInfoDTO>> GetByLawyerIdAsync(int lawyerId, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.CaseInfos.AsNoTracking().Where(c => c.LawyerId == lawyerId);
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToDto(c))
                .ToListAsync();

            return new PagedResult<caseInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<caseInfoListDTO>> GetAllWithDetailsAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = from c in _context.CaseInfos.AsNoTracking()
                        join u in _context.Users on c.UserId equals u.Id into userGroup
                        from u in userGroup.DefaultIfEmpty()
                        join l in _context.LawyerInfos on c.LawyerId equals l.Id into lawyerGroup
                        from l in lawyerGroup.DefaultIfEmpty()
                        select new caseInfoListDTO
                        {
                            Id = c.Id,
                            CaseId = c.CaseId,
                            Date = c.Date,
                            UserId = c.UserId,
                            UserName = u != null ? u.FullName : null,
                            LawyerId = c.LawyerId,
                            LawyerName = l != null ? (l.FirstName + " " + l.LastName) : null,
                            CaseNumber = c.CaseNumber,
                            CourtName = c.Court,
                            Status = c.Status,
                            HearingDate = c.NextHearing,
                            Action = c.Status.ToString()
                        };

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.Date)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<caseInfoListDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<caseInfoDTO> AddAsync(caseInfoDTO dto)
        {
            var entity = new CaseInfo
            {
                CaseId = dto.CaseId,
                CaseType = dto.CaseType,
                Date = dto.Date,
                UserId = dto.UserId,
                LawyerId = dto.LawyerId,
                SubmissionMethod = dto.SubmissionMethod,
                File_Location = dto.File_Location,
                File_Path = dto.File_Path,
                Appointment_Type = dto.Appointment_Type,
                AppointmentDate = dto.AppointmentDate,
                Status = dto.Status,
                CaseNumber = dto.CaseNumber,
                Court = dto.Court,
                ScheduleStatus = dto.ScheduleStatus,
                NextHearing = dto.NextHearing,
                Under_Section = dto.Under_Section,
                Advocate = dto.Advocate,
                Advocate2 = dto.Advocate2,
                CreatedBy = dto.CreatedBy ?? "system",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = dto.UpdatedBy ?? "system",
                UpdatedOn = DateTime.UtcNow
            };
            await _context.CaseInfos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return MapToDto(entity);
        }

        public async Task<caseInfoDTO?> UpdateAsync(caseInfoDTO dto)
        {
            var existing = await _context.CaseInfos.FirstOrDefaultAsync(c => c.Id == dto.Id);
            if (existing == null) return null;

            existing.CaseId = dto.CaseId;
            existing.CaseType = dto.CaseType;
            existing.Date = dto.Date;
            existing.UserId = dto.UserId;
            existing.LawyerId = dto.LawyerId;
            existing.SubmissionMethod = dto.SubmissionMethod;
            existing.File_Location = dto.File_Location;
            existing.File_Path = dto.File_Path;
            existing.Appointment_Type = dto.Appointment_Type;
            existing.AppointmentDate = dto.AppointmentDate;
            existing.Status = dto.Status;
            existing.CaseNumber = dto.CaseNumber;
            existing.Court = dto.Court;
            existing.ScheduleStatus = dto.ScheduleStatus;
            existing.NextHearing = dto.NextHearing;
            existing.Under_Section = dto.Under_Section;
            existing.Advocate = dto.Advocate;
            existing.Advocate2 = dto.Advocate2;
            existing.UpdatedBy = dto.UpdatedBy;
            existing.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToDto(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.CaseInfos.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return false;
            _context.CaseInfos.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(caseInfoDTO CaseInfo, List<caseNoteDTO> CaseNotes)> ScrapeCaseDetailsAsync(int districtId, string caseNo, string caseYear, string? caseDescription = null)
        {
            try
            {
                string html = await _httpClient.GetStringAsync("https://cases.districtcourtssindh.gos.pk/case-search");
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);

                string token = doc.DocumentNode
                    .SelectSingleNode("//input[@name='_token']")
                    ?.GetAttributeValue("value", "") ?? string.Empty;

                var form = new Dictionary<string, string>
                {
                    { "_token", token },
                    { "district", districtId.ToString() },
                    { "caseno", caseNo },
                    { "caseyear", caseYear },
                    { "courttype", "0" },
                    { "casecategory", "0" },
                    { "policeStation", "0" },
                    { "firno", "" },
                    { "firyear", "" },
                    { "pname", "" }
                };

                var response = await _httpClient.PostAsync(
                    "https://cases.districtcourtssindh.gos.pk/case-search",
                    new FormUrlEncodedContent(form));

                string resultHtml = await response.Content.ReadAsStringAsync();
                HtmlDocument resultDoc = new HtmlDocument();
                resultDoc.LoadHtml(resultHtml);

                // Find the case in search results and extract casecode from eye icon button
                string caseCode = string.Empty;
                var searchResultRows = resultDoc.DocumentNode.SelectNodes("//table[contains(@class, 'table')]//tbody//tr");

                if (searchResultRows != null)
                {
                    foreach (var row in searchResultRows)
                    {
                        var cells = row.SelectNodes("td");
                        if (cells != null && cells.Count >= 2)
                        {
                            var caseText = cells[1].InnerText.Trim();
                            // Decode HTML entities
                            caseText = System.Net.WebUtility.HtmlDecode(caseText);
                            // Normalize spaces and special characters for comparison
                            caseText = System.Text.RegularExpressions.Regex.Replace(caseText, @"\s+", " ");

                            // Check if this row contains our case number and year
                            bool matchesCaseNo = caseText.Contains(caseNo) && caseText.Contains(caseYear);

                            // If caseDescription is provided, also check for that
                            bool matchesDescription = true;
                            if (!string.IsNullOrEmpty(caseDescription))
                            {
                                // Decode HTML entities in caseDescription as well for comparison
                                var decodedDescription = System.Net.WebUtility.HtmlDecode(caseDescription);
                                // Normalize spaces
                                decodedDescription = System.Text.RegularExpressions.Regex.Replace(decodedDescription, @"\s+", " ");

                                // Split description into words and check if key words match
                                var descriptionWords = decodedDescription.Split(new[] { ' ', ',', '/', 'V', 'S' }, StringSplitOptions.RemoveEmptyEntries);
                                int matchedWords = 0;
                                foreach (var word in descriptionWords)
                                {
                                    if (word.Length > 3 && caseText.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        matchedWords++;
                                    }
                                }
                                // Require at least 2 significant words to match
                                matchesDescription = matchedWords >= 2;
                            }

                            if (matchesCaseNo && matchesDescription)
                            {
                                // Find the eye icon button in this row
                                var eyeButton = row.SelectSingleNode(".//button[@name='pview']");
                                if (eyeButton != null)
                                {
                                    caseCode = eyeButton.GetAttributeValue("id", "");
                                    break;
                                }
                            }
                        }
                    }
                }

                if (string.IsNullOrEmpty(caseCode))
                {
                    throw new Exception($"Case {caseNo}/{caseYear} not found in search results");
                }

                // Make second request to get case profile popup data
                var profileForm = new Dictionary<string, string>
                {
                    { "_token", token },
                    { "casecode", caseCode }
                };

                var profileResponse = await _httpClient.PostAsync(
                    "https://cases.districtcourtssindh.gos.pk/case-profile",
                    new FormUrlEncodedContent(profileForm));

                string profileHtml = await profileResponse.Content.ReadAsStringAsync();
                HtmlDocument profileDoc = new HtmlDocument();
                profileDoc.LoadHtml(profileHtml);

                var caseInfo = new caseInfoDTO
                {
                    CaseNumber = caseNo + "/" + caseYear,
                    Court = ExtractValue(profileDoc, "Court"),
                    Under_Section = ExtractValue(profileDoc, "Under Section"),
                    Advocate = ExtractValue(profileDoc, "Advocate 1"),
                    Advocate2 = ExtractValue(profileDoc, "Advocate 2")
                };

                var caseNotes = new List<caseNoteDTO>();
                // Find the table with diary entries (has th with "Diary" and "Date")
                var diaryTable = profileDoc.DocumentNode.SelectSingleNode("//table[.//th[contains(text(), 'Diary')] and .//th[contains(text(), 'Date')]]");
                if (diaryTable != null)
                {
                    var diaryRows = diaryTable.SelectNodes(".//tbody//tr");
                    if (diaryRows != null)
                    {
                        foreach (var row in diaryRows)
                        {
                            var cells = row.SelectNodes("td");
                            if (cells != null && cells.Count >= 3)
                            {
                                // First column is S.No, second is Diary (notes), third is Date
                                var dateText = cells[2].InnerText.Trim();
                                // Remove <kbd> tags if present
                                dateText = System.Net.WebUtility.HtmlDecode(dateText);
                                var notesText = System.Net.WebUtility.HtmlDecode(cells[1].InnerText.Trim());

                                caseNotes.Add(new caseNoteDTO
                                {
                                    Date = ParseDate(dateText),
                                    Notes = notesText
                                });
                            }
                        }
                    }
                }

                return (caseInfo, caseNotes);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error scraping case details: {ex.Message}", ex);
            }
        }

        private string ExtractValue(HtmlDocument doc, string label)
        {
            // Try to find th with the label and get the next td
            var thNodes = doc.DocumentNode.SelectNodes($"//th[contains(text(), '{label}')]");
            if (thNodes != null)
            {
                foreach (var thNode in thNodes)
                {
                    var parentRow = thNode.ParentNode;
                    if (parentRow != null)
                    {
                        var thIndex = parentRow.ChildNodes.IndexOf(thNode);
                        // Find the next td after this th
                        for (int i = thIndex + 1; i < parentRow.ChildNodes.Count; i++)
                        {
                            var sibling = parentRow.ChildNodes[i];
                            if (sibling.NodeType == HtmlAgilityPack.HtmlNodeType.Element && sibling.Name == "td")
                            {
                                return System.Net.WebUtility.HtmlDecode(sibling.InnerText.Trim());
                            }
                        }
                    }
                }
            }

            // Fallback: try to find td with the label and get the next sibling
            var tdNodes = doc.DocumentNode.SelectNodes($"//td[contains(text(), '{label}')]");
            if (tdNodes != null)
            {
                foreach (var tdNode in tdNodes)
                {
                    var nextSibling = tdNode.NextSibling;
                    while (nextSibling != null && nextSibling.NodeType == HtmlAgilityPack.HtmlNodeType.Text)
                    {
                        nextSibling = nextSibling.NextSibling;
                    }
                    if (nextSibling != null && nextSibling.NodeType == HtmlAgilityPack.HtmlNodeType.Element)
                    {
                        return System.Net.WebUtility.HtmlDecode(nextSibling.InnerText.Trim());
                    }
                }
            }
            return string.Empty;
        }

        private DateTime? ParseDate(string dateStr)
        {
            if (DateTime.TryParse(dateStr, out var date))
                return date;
            return null;
        }
    }
}
