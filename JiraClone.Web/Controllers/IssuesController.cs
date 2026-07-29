
using JiraClone.Web.Data;
using JiraClone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class IssuesController : Controller
{
    private readonly AppDbContext _context;

    public IssuesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: ISSUES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Issues.ToListAsync());
    }

    // GET: ISSUES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var issue = await _context.Issues
            .FirstOrDefaultAsync(m => m.Id == id);
        if (issue == null)
        {
            return NotFound();
        }

        return View(issue);
    }

    // GET: ISSUES/Create
    public IActionResult Create()
    {
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name");
        return View();
    }

    // POST: ISSUES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,Status,ProjectId,AssigneeId")] Issue issue)
    {
        if (ModelState.IsValid)
        {
            _context.Add(issue);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", issue.ProjectId);
        return View(issue);
    }

    // GET: ISSUES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var issue = await _context.Issues.FindAsync(id);
        if (issue == null)
        {
            return NotFound();
        }
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", issue.ProjectId);
        return View(issue);
    }

    // POST: ISSUES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,Status,ProjectId,AssigneeId")] Issue issue)
    {
        if (id != issue.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(issue);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IssueExists(issue.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", issue.ProjectId);

        return View(issue);
    }

    // GET: ISSUES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var issue = await _context.Issues
            .FirstOrDefaultAsync(m => m.Id == id);
        if (issue == null)
        {
            return NotFound();
        }

        return View(issue);
    }

    // POST: ISSUES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue != null)
        {
            _context.Issues.Remove(issue);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Board()
    {
        var issues = await _context.Issues.Include(i => i.Project).ToListAsync();

        var model = new Dictionary<JiraClone.Web.Models.IssueStatus, List<JiraClone.Web.Models.Issue>>
    {
        { JiraClone.Web.Models.IssueStatus.Todo, issues.Where(i => i.Status == JiraClone.Web.Models.IssueStatus.Todo).ToList() },
        { JiraClone.Web.Models.IssueStatus.InProgress, issues.Where(i => i.Status == JiraClone.Web.Models.IssueStatus.InProgress).ToList() },
        { JiraClone.Web.Models.IssueStatus.Done, issues.Where(i => i.Status == JiraClone.Web.Models.IssueStatus.Done).ToList() }
    };

        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, JiraClone.Web.Models.IssueStatus newStatus)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null) return NotFound();

        issue.Status = newStatus;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Board));
    }

    private bool IssueExists(int? id)
    {
        return _context.Issues.Any(e => e.Id == id);
    }
}
