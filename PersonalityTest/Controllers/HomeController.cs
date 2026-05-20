using PersonalityTest.Models;
using System.Web.Mvc;

namespace PersonalityTest.Controllers
{
    public class HomeController : Controller
    {
        // ✅ Main test page
        public ActionResult Index()
        {
            return View();
        }

        // ✅ Show personality result based on image selected
        public ActionResult Result(int imageNumber)
        {
            PersonalityResult result = GetPersonalityResult(imageNumber);
            return View(result);
        }

        // ✅ About page
        public ActionResult About()
        {
            return View();
        }

        // ✅ Logic to determine personality based on image
        private PersonalityResult GetPersonalityResult(int imageNumber)
        {
            switch (imageNumber)
            {
                case 1:
                    return new PersonalityResult
                    {
                        ImageNumber = 1,
                        PersonalityType = "🦁 The Leader",
                        Description = "You are a natural born leader! " +
                            "You see the big picture and love taking charge. " +
                            "People look up to you for guidance and direction.",
                        Strengths = "Confident, Decisive, Strategic, Inspiring",
                        Weaknesses = "Can be stubborn, Impatient, " +
                            "Dominating at times",
                        Color = "#e74c3c"
                    };

                case 2:
                    return new PersonalityResult
                    {
                        ImageNumber = 2,
                        PersonalityType = "🎨 The Creative",
                        Description = "You are highly creative and imaginative! " +
                            "You think outside the box and see beauty " +
                            "where others don't. Art and expression " +
                            "are your superpowers.",
                        Strengths = "Innovative, Artistic, Open-minded, Visionary",
                        Weaknesses = "Disorganized, Dreamy, " +
                            "Can struggle with deadlines",
                        Color = "#9b59b6"
                    };

                case 3:
                    return new PersonalityResult
                    {
                        ImageNumber = 3,
                        PersonalityType = "🤝 The Diplomat",
                        Description = "You are a peacemaker and great mediator! " +
                            "You care deeply about harmony and " +
                            "relationships. People trust you with " +
                            "their secrets.",
                        Strengths = "Empathetic, Cooperative, Trustworthy, Caring",
                        Weaknesses = "Avoids conflict, People-pleaser, " +
                            "Indecisive",
                        Color = "#27ae60"
                    };

                case 4:
                    return new PersonalityResult
                    {
                        ImageNumber = 4,
                        PersonalityType = "🔬 The Analyst",
                        Description = "You are a deep thinker and problem solver! " +
                            "You love data, logic, and finding " +
                            "solutions. You are the smartest person " +
                            "in the room.",
                        Strengths = "Logical, Detail-oriented, Systematic, " +
                            "Intelligent",
                        Weaknesses = "Overthinks, Can be cold, " +
                            "Perfectionist",
                        Color = "#2980b9"
                    };

                default:
                    return new PersonalityResult
                    {
                        ImageNumber = 1,
                        PersonalityType = "🌟 The Explorer",
                        Description = "You are unique and hard to define! " +
                            "You love adventure and trying new things.",
                        Strengths = "Adaptable, Curious, Bold",
                        Weaknesses = "Restless, Unfocused",
                        Color = "#f39c12"
                    };
            }
        }
    }
}