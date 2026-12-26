using Microsoft.AspNetCore.Mvc.Rendering;

namespace BonusPlus.Common.BaseModels
{
    // Всичко, което е нужно за страниране. Ползва се и от частичния изглед _Pager.
    public class BaseTableViewModel
    {
        public const int RECORDS_PER_PAGE = 10;
        public const int DEFAULT_PAGE = 1;

        public int RecordsTotal { get; set; }
        public int RecordsPerPage { get; set; } = RECORDS_PER_PAGE;
        public int PageNumber { get; set; } = DEFAULT_PAGE;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public static readonly List<SelectListItem> RecordsPerPageOptions = new List<SelectListItem>
        {
            new SelectListItem { Text = "5", Value = "5" },
            new SelectListItem { Text = "10", Value = "10" },
            new SelectListItem { Text = "20", Value = "20" },
            new SelectListItem { Text = "50", Value = "50" },
        };
    }

    public class BaseTableViewModel<T> : BaseTableViewModel
    {
        public List<T> Data { get; set; } = new List<T>();

        // Брои записите и взима от базата само тези за текущата страница.
        public void LoadPage(IQueryable<T> query)
        {
            // Номерът и броят идват от адреса, затова може да са невалидни.
            if (!RecordsPerPageOptions.Any(o => o.Value == RecordsPerPage.ToString()))
                RecordsPerPage = RECORDS_PER_PAGE;

            RecordsTotal = query.Count();
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)RecordsTotal / RecordsPerPage));
            PageNumber = Math.Clamp(PageNumber, 1, TotalPages);

            int start = (PageNumber - 1) * RecordsPerPage;
            Data = query.Skip(start).Take(RecordsPerPage).ToList();
        }
    }
}
