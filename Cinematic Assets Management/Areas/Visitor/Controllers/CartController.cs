using Cinematic_Assets_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;


namespace ECommerce517.Areas.Customer.Controllers
{
    [Area(SD.VisitorArea)]
    [Authorize]
    public class CartController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Cart> _cart;
        private readonly IRepository<Promotion> _promotion;

        public CartController(UserManager<ApplicationUser> userManager, IRepository<Cart> cart
            , IRepository<Promotion> promotion)
        {
            _userManager = userManager;
            _cart = cart;
            _promotion = promotion;
        }




        public async Task<IActionResult> AddToCart(CartInfo cartInfo)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }


            //solev issue  => duplication
            var exist = await _cart.GetOneAsync(e => e.MovieId == cartInfo.MovieId && e.ApplicationUserId == user.Id);
            if (exist is not null)
            {
                exist.Count += cartInfo.Count;
                await _cart.CommitAsync();
            }

            // add to => cart

            await _cart.CreateAsync(new Cart()
            {

                MovieId = cartInfo.MovieId,
                ApplicationUserId = user.Id,
                Count = cartInfo.Count

            });
            await _cart.CommitAsync();


            TempData["success-notification"] = "Product Added Successfully to Cart";

            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> Index(string? code = null)
        {



            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            var carts = await _cart.GetAsync(e => e.ApplicationUserId == user.Id, includes: [e => e.Movie]);

            if (carts is null) { return NotFound(); }



            var total = carts.Sum(e => e.Movie.Price * e.Count);


            if (code is not null)
            {
                var promotion = await _promotion.GetOneAsync(e => e.Code == code);

                if (promotion is null || !promotion.Status || promotion.ValidTo < DateTime.UtcNow || promotion.NumberOfUse > 3)
                {
                    TempData["error-notification"] = "Promotion code is not valid or Expired!";

                }
                else
                {

                    promotion.NumberOfUse++;
                    await _promotion.CommitAsync();

                    TempData["success-notification"] = "Promotion code Applied";

                    total = total - (total * promotion.Discount / 100);
                }
            }

            ViewBag.total = total;

            return View(carts);
        }


        public async Task<IActionResult> IncrementCart(int MovieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var exist = await _cart.GetOneAsync(e => e.MovieId == MovieId && e.ApplicationUserId == user.Id);

            if (exist is null)
            {
                return NotFound();
            }
            exist.Count++;
            await _cart.CommitAsync();
            return RedirectToAction("Index", "Cart");

        }
        public async Task<IActionResult> DecrementCart(int MovieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var exist = await _cart.GetOneAsync(e => e.MovieId == MovieId && e.ApplicationUserId == user.Id);

            if (exist is null)
            {
                return NotFound();
            }


            if (exist.Count == 1)
            {
                TempData["error-notification"] = "Must be 1 item at least";
                return RedirectToAction("Index", "Cart");
            }

            exist.Count--;
            await _cart.CommitAsync();

            return RedirectToAction("Index", "Cart");

        }
        public async Task<IActionResult> DeleteCart(int MovieId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            var cartitem = await _cart.GetOneAsync(e => e.MovieId == MovieId);

            if (cartitem is null)
                return BadRequest();

            _cart.Delete(cartitem);

            await _cart.CommitAsync();


            TempData["success-notification"] = "Removed  Successfully From Cart";

            return RedirectToAction("Index", "Cart");
        }
        public async Task<IActionResult> Pay()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            var carts = await _cart.GetAsync(e => e.ApplicationUserId == user.Id, includes: [e => e.Movie]);

            if (carts is null) { return NotFound(); }



            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/checkout/success",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
            };

            foreach (var item in carts)
            {

                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Movie.Name,
                            Description = item.Movie.Description,
                          
                        },
                        UnitAmount = (long)item.Movie.Price * 100,
                    },
                    Quantity =(long)item.Count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);



       

        }

    }
}
