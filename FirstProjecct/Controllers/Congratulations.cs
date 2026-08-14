
using Microsoft.AspNetCore.Mvc;

namespace FirstProjecct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MyFirstApiController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Hello, World!";
        }

        [HttpGet("sum/{N1}/{N2}")]
        public int Sum(int N1, int N2)
        {
            return N1 + N2;
        }

        // =========================================================
        // WEDDING PAGE
        // =========================================================

        [HttpGet("wedding")]
        public IActionResult Wedding()
        {
            string html = @"
<!DOCTYPE html>

<html lang='en'>

<head>

<meta charset='UTF-8'>

<meta name='viewport'
      content='width=device-width, initial-scale=1.0'>

<title>A Special Day ❤️</title>


<style>

/* =========================================================
   GENERAL
========================================================= */

* {
    box-sizing: border-box;
}

html {
    scroll-behavior: smooth;
}

body {

    margin: 0;

    min-height: 100vh;

    font-family:
        Georgia,
        'Times New Roman',
        serif;

    color: #5d4037;

    background:
        linear-gradient(
            135deg,
            #fff5f7,
            #fce4ec,
            #fff8e1
        );

    overflow-x: hidden;
}


/* =========================================================
   OPENING SCREEN
========================================================= */

.opening {

    position: fixed;

    inset: 0;

    z-index: 9999;

    display: flex;

    justify-content: center;

    align-items: center;

    text-align: center;

    background:
        radial-gradient(
            circle at center,
            #fff8fb,
            #f8bbd0,
            #f48fb1
        );

    transition:
        opacity 1.2s ease,
        visibility 1.2s ease;
}


.opening.hidden {

    opacity: 0;

    visibility: hidden;

    pointer-events: none;
}


.opening-content {

    padding: 30px;

    animation:
        openingAppear 1.5s ease;
}


@keyframes openingAppear {

    from {

        opacity: 0;

        transform:
            translateY(30px)
            scale(0.9);
    }

    to {

        opacity: 1;

        transform:
            translateY(0)
            scale(1);
    }
}


.opening-ring {

    font-size: 75px;

    margin-bottom: 15px;

    animation:
        ringFloat 2s ease-in-out infinite;
}


@keyframes ringFloat {

    0%,
    100% {
        transform: translateY(0);
    }

    50% {
        transform: translateY(-12px);
    }
}


.opening h1 {

    font-size: 42px;

    color: #ad1457;

    margin: 10px 0;
}


.opening p {

    font-size: 20px;

    color: #795548;

    margin-bottom: 35px;
}


.open-button {

    border: none;

    padding: 16px 35px;

    border-radius: 50px;

    font-family: Georgia, serif;

    font-size: 19px;

    color: white;

    background:
        linear-gradient(
            135deg,
            #e91e63,
            #ad1457
        );

    cursor: pointer;

    box-shadow:
        0 10px 30px
        rgba(173,20,87,0.35);

    transition:
        transform 0.3s ease,
        box-shadow 0.3s ease;
}


.open-button:hover {

    transform:
        scale(1.08);

    box-shadow:
        0 15px 40px
        rgba(173,20,87,0.45);
}


/* =========================================================
   MAIN PAGE
========================================================= */

.page {

    min-height: 100vh;

    padding:
        70px 20px;
}


.card {

    width: 95%;

    max-width: 900px;

    margin: auto;

    padding: 50px 45px;

    text-align: center;

    background:
        rgba(255,255,255,0.94);

    border-radius: 35px;

    box-shadow:
        0 20px 70px
        rgba(0,0,0,0.17);

    animation:
        cardReveal 1.5s ease;
}


@keyframes cardReveal {

    from {

        opacity: 0;

        transform:
            translateY(50px);
    }

    to {

        opacity: 1;

        transform:
            translateY(0);
    }
}


/* =========================================================
   HEART
========================================================= */

.main-heart {

    font-size: 70px;

    animation:
        heartbeat 1.6s infinite;
}


@keyframes heartbeat {

    0% {
        transform: scale(1);
    }

    25% {
        transform: scale(1.15);
    }

    40% {
        transform: scale(1);
    }

    60% {
        transform: scale(1.12);
    }

    100% {
        transform: scale(1);
    }
}


/* =========================================================
   TITLE
========================================================= */

h1 {

    font-size: 48px;

    color: #ad1457;

    margin:
        10px 0 5px;

    animation:
        glow 3s
        ease-in-out
        infinite alternate;
}


@keyframes glow {

    from {

        text-shadow:
            0 0 5px
            rgba(233,30,99,0.2);
    }

    to {

        text-shadow:
            0 0 25px
            rgba(233,30,99,0.55);
    }
}


.subtitle {

    font-size: 25px;

    color: #795548;

    margin-top: 5px;
}


/* =========================================================
   DIVIDER
========================================================= */

.divider {

    width: 200px;

    height: 2px;

    margin:
        30px auto;

    background:
        #e91e63;

    position: relative;
}


.divider::after {

    content: '🌸';

    position: absolute;

    left: 50%;

    top: -15px;

    transform:
        translateX(-50%);

    background: white;

    padding:
        0 12px;
}


/* =========================================================
   DATE
========================================================= */

.date {

    font-size: 31px;

    font-weight: bold;

    color: #c2185b;

    letter-spacing: 2px;

    margin-top: 20px;

    animation:
        dateGlow 2s
        ease-in-out
        infinite alternate;
}


@keyframes dateGlow {

    from {

        transform: scale(1);

        opacity: 0.85;
    }

    to {

        transform: scale(1.05);

        opacity: 1;
    }
}


.date-description {

    font-size: 18px;

    font-style: italic;

    color: #8d6e63;

    margin-top: 10px;
}


/* =========================================================
   MESSAGE
========================================================= */

.message {

    max-width: 700px;

    margin:
        35px auto;

    font-size: 20px;

    line-height: 1.9;

    color: #5d4037;
}


/* =========================================================
   PHOTO FRAME
========================================================= */

.photo-frame {

    margin:
        40px auto;

    padding: 12px;

    max-width: 700px;

    background:
        linear-gradient(
            135deg,
            #f8bbd0,
            #fff8e1,
            #f48fb1
        );

    border-radius: 28px;

    box-shadow:
        0 15px 45px
        rgba(0,0,0,0.2);
}


.photo {

    display: block;

    width: 100%;

    max-height: 550px;

    object-fit: contain;

    border-radius: 20px;

    background: white;

    transition:
        transform 0.5s ease;
}


.photo:hover {

    transform:
        scale(1.02);
}


/* =========================================================
   FINAL MESSAGE
========================================================= */

.final-message {

    margin-top: 40px;

    padding: 30px;

    border-radius: 25px;

    background:
        linear-gradient(
            135deg,
            #fff5f7,
            #fff8e1
        );

    border:
        1px solid
        rgba(233,30,99,0.15);
}


.final-message h2 {

    color: #ad1457;

    font-size: 28px;
}


.final-message p {

    font-size: 19px;

    line-height: 1.8;
}


/* =========================================================
   FOOTER
========================================================= */

.footer {

    margin-top: 40px;

    color: #8d6e63;

    font-size: 18px;
}


.signature {

    margin-top: 10px;

    color: #ad1457;

    font-size: 22px;
}


/* =========================================================
   FALLING FLOWERS
========================================================= */

.flower {

    position: fixed;

    top: -50px;

    pointer-events: none;

    z-index: 1000;

    animation:
        fall linear forwards;
}


@keyframes fall {

    from {

        transform:
            translateY(-50px)
            rotate(0deg);

        opacity: 1;
    }

    to {

        transform:
            translateY(110vh)
            rotate(360deg);

        opacity: 0;
    }
}


/* =========================================================
   FLOATING HEARTS
========================================================= */

.heart-float {

    position: fixed;

    bottom: -50px;

    pointer-events: none;

    z-index: 1000;

    animation:
        floatHeart linear forwards;
}


@keyframes floatHeart {

    0% {

        transform:
            translateY(0)
            scale(0.7);

        opacity: 0;
    }

    20% {

        opacity: 1;
    }

    100% {

        transform:
            translateY(-110vh)
            scale(1.4);

        opacity: 0;
    }
}


/* =========================================================
   CONFETTI
========================================================= */

.confetti {

    position: fixed;

    top: -20px;

    pointer-events: none;

    z-index: 10000;

    animation:
        confettiFall linear forwards;
}


@keyframes confettiFall {

    from {

        transform:
            translateY(-20px)
            rotate(0deg);

        opacity: 1;
    }

    to {

        transform:
            translateY(110vh)
            rotate(720deg);

        opacity: 0;
    }
}


/* =========================================================
   MOBILE
========================================================= */

@media (max-width: 600px) {

    .page {
        padding: 30px 10px;
    }

    .card {
        padding: 35px 20px;
    }

    .opening h1 {
        font-size: 32px;
    }

    h1 {
        font-size: 36px;
    }

    .subtitle {
        font-size: 21px;
    }

    .date {
        font-size: 24px;
    }

    .message {
        font-size: 17px;
    }

    .main-heart {
        font-size: 55px;
    }

}


/* =========================================================
   REDUCED MOTION
========================================================= */

@media (prefers-reduced-motion: reduce) {

    *,
    *::before,
    *::after {

        animation-duration: 0.01ms !important;

        animation-iteration-count: 1 !important;

        scroll-behavior: auto !important;
    }

}

</style>

</head>


<body>


<!-- =====================================================
     OPENING SCREEN
===================================================== -->

<div
    class='opening'
    id='opening'
>

    <div class='opening-content'>

        <div class='opening-ring'>
            💍
        </div>

        <h1>
            A Special Message
        </h1>

        <p>
            For a very special friend ❤️
        </p>

        <button
            class='open-button'
            onclick='openPage()'
        >
            ✨ Tap to Open ✨
        </button>

    </div>

</div>



<!-- =====================================================
     MAIN PAGE
===================================================== -->

<main class='page'>

<div class='card'>


    <div class='main-heart'>
        ❤️
    </div>


    <h1>
        Congratulations, Abdo!
    </h1>


    <div class='subtitle'>
        To my dear friend
    </div>


    <div class='divider'></div>


    <div class='date'>
        🌸 11 August 2026 🌸
    </div>


    <div class='date-description'>
        The beginning of a beautiful new chapter
    </div>


    <p class='message'>

        Today is not just another day.

        <br>

        It is the beginning of a beautiful
        journey filled with love,
        happiness and unforgettable memories.

        <br><br>

        I wish you and your partner
        a lifetime filled with laughter,
        peace, love and countless
        beautiful moments together.

        <br><br>

        May every day ahead be
        more beautiful than the last.

        <br><br>

        Congratulations on your wedding!
        🥂💍❤️

    </p>


    <!-- =================================================
         PHOTO
    ================================================= -->

    <div class='photo-frame'>

        <img
            class='photo'
            src='/images/wedding.jpg'
            alt='Beautiful Wedding Memory'
        />

    </div>


    <!-- =================================================
         FINAL MESSAGE
    ================================================= -->

    <div class='final-message'>

        <h2>
            💌 A Little Message For You
        </h2>

        <p>

            My friend, I am truly happy
            to see you starting this new
            chapter of your life.

            <br><br>

            May your home always be filled
            with love, your hearts with
            happiness, and your lives with
            beautiful memories.

            <br><br>

            Wishing you both
            a lifetime of happiness. ❤️

        </p>

    </div>


    <div class='footer'>

        🌸 With love and best wishes 🌸

        <div class='signature'>
            ❤️ Congratulations ❤️
        </div>

        <div style='margin-top:15px;'>
            💍 🌹 🌸 🥂 🌸 🌹 💍
        </div>

    </div>


</div>

</main>



<!-- =====================================================
     JAVASCRIPT ANIMATIONS
===================================================== -->

<script>


/* =====================================================
   OPEN PAGE
===================================================== */

function openPage() {

    const opening =
        document.getElementById('opening');

    opening.classList.add('hidden');


    /* Celebration */

    for (
        let i = 0;
        i < 35;
        i++
    ) {

        setTimeout(
            createConfetti,
            i * 50
        );

    }


    /* Initial hearts */

    for (
        let i = 0;
        i < 8;
        i++
    ) {

        setTimeout(
            createHeart,
            i * 150
        );

    }


    /* Initial flowers */

    for (
        let i = 0;
        i < 10;
        i++
    ) {

        setTimeout(
            createFlower,
            i * 180
        );

    }

}


/* =====================================================
   FLOWERS
===================================================== */

function createFlower() {

    const flower =
        document.createElement('div');

    flower.className =
        'flower';


    const flowers = [

        '🌸',
        '🌺',
        '🌷',
        '🌹',
        '💮',
        '🌼'

    ];


    flower.innerHTML =
        flowers[
            Math.floor(
                Math.random()
                * flowers.length
            )
        ];


    flower.style.left =
        Math.random() * 100 + 'vw';


    flower.style.fontSize =
        (18 + Math.random() * 25)
        + 'px';


    flower.style.animationDuration =
        (5 + Math.random() * 6)
        + 's';


    document.body.appendChild(
        flower
    );


    setTimeout(
        () => flower.remove(),
        12000
    );

}


/* =====================================================
   HEARTS
===================================================== */

function createHeart() {

    const heart =
        document.createElement('div');

    heart.className =
        'heart-float';


    const hearts = [

        '❤️',
        '💕',
        '💗',
        '💖',
        '💘'

    ];


    heart.innerHTML =
        hearts[
            Math.floor(
                Math.random()
                * hearts.length
            )
        ];


    heart.style.left =
        Math.random() * 100 + 'vw';


    heart.style.fontSize =
        (18 + Math.random() * 25)
        + 'px';


    heart.style.animationDuration =
        (6 + Math.random() * 5)
        + 's';


    document.body.appendChild(
        heart
    );


    setTimeout(
        () => heart.remove(),
        12000
    );

}


/* =====================================================
   CONFETTI
===================================================== */

function createConfetti() {

    const confetti =
        document.createElement('div');

    confetti.className =
        'confetti';


    const pieces = [

        '✨',
        '💖',
        '🌸',
        '💕',
        '💍',
        '⭐'

    ];


    confetti.innerHTML =
        pieces[
            Math.floor(
                Math.random()
                * pieces.length
            )
        ];


    confetti.style.left =
        Math.random() * 100 + 'vw';


    confetti.style.fontSize =
        (15 + Math.random() * 20)
        + 'px';


    confetti.style.animationDuration =
        (3 + Math.random() * 4)
        + 's';


    document.body.appendChild(
        confetti
    );


    setTimeout(
        () => confetti.remove(),
        8000
    );

}


/* =====================================================
   CONTINUOUS ANIMATIONS
===================================================== */

setInterval(
    createFlower,
    900
);


setInterval(
    createHeart,
    1400
);


/* =====================================================
   INITIAL BACKGROUND EFFECTS
===================================================== */

for (
    let i = 0;
    i < 6;
    i++
) {

    setTimeout(
        createFlower,
        i * 400
    );

}


</script>


</body>

</html>
";

            return Content(
                html,
                "text/html"
            );
        }
    }
}

