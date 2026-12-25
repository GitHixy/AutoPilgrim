"""
Generates AutoPilgrim's icon (icon.png, 512x512).

Same panel language as AutoPalace and the other GitHixy plugins - deep-navy glass and brass - so they
read as siblings. The subject: Pilgrim's Traverse, a votive candelabra lit before a church window, and the same brass "play" badge for the autopilot.

Run from the repository root:  python tools/make_icon.py
"""
from PIL import Image, ImageDraw, ImageFilter

INK_TOP = (0x1A, 0x24, 0x3A)
INK_BOTTOM = (0x05, 0x08, 0x0F)
GOLD = (0xD6, 0xB0, 0x68)
GOLD_BRIGHT = (0xF6, 0xDE, 0xA2)
GOLD_DEEP = (0x8A, 0x6A, 0x2E)
CRYSTAL = (0x6F, 0xB8, 0xE0)
CRYSTAL_HOT = (0xD8, 0xF2, 0xFF)
LINE = (0x2C, 0x38, 0x4D)

SS = 4
SIZE = 512
CORNER = 112


def S(v):
    return int(round(v * SS))


def layer():
    return Image.new('RGBA', (SIZE * SS, SIZE * SS), (0, 0, 0, 0))


def background():
    img = Image.new('RGBA', (SIZE * SS, SIZE * SS))
    d = ImageDraw.Draw(img)
    for y in range(SIZE * SS):
        t = y / (SIZE * SS - 1)
        c = tuple(int(INK_TOP[i] + (INK_BOTTOM[i] - INK_TOP[i]) * t) for i in range(3))
        d.line([(0, y), (SIZE * SS, y)], fill=c + (255,))
    glow = layer()
    g = ImageDraw.Draw(glow)
    g.ellipse([S(130), S(170), S(382), S(470)], fill=CRYSTAL + (90,))
    glow = glow.filter(ImageFilter.GaussianBlur(S(55)))
    img.alpha_composite(glow)
    return img


def candle(d, x, top, bottom, half):
    """One candle of the candelabra: wax, a drip on one side, and its cup."""
    d.rounded_rectangle([S(x - half), S(top), S(x + half), S(bottom)], S(4), fill=(0xF1, 0xEA, 0xDA, 255))
    d.rectangle([S(x + half * 0.35), S(top + 6), S(x + half), S(bottom)], fill=(0xC9, 0xC2, 0xB4, 255))
    d.rounded_rectangle([S(x - half - 8), S(bottom - 4), S(x + half + 8), S(bottom + 8)], S(5), fill=GOLD_BRIGHT + (255,))


def flame(img, x, base, size):
    glow = layer()
    ImageDraw.Draw(glow).ellipse([S(x - size * 1.5), S(base - size * 2.6), S(x + size * 1.5), S(base + size * 0.6)], fill=GOLD_BRIGHT + (170,))
    img.alpha_composite(glow.filter(ImageFilter.GaussianBlur(S(size * 0.55))))
    body = layer()
    d = ImageDraw.Draw(body)
    for scale, colour in ((1.0, GOLD_BRIGHT), (0.55, (0xFF, 0xFB, 0xEC))):
        r, h = size * 0.5 * scale, size * 1.9 * scale
        d.ellipse([S(x - r), S(base - 2 * r), S(x + r), S(base)], fill=colour + (255,))
        d.polygon([(S(x - r * 0.96), S(base - r * 1.25)), (S(x), S(base - h)), (S(x + r * 0.96), S(base - r * 1.25))], fill=colour + (255,))
    img.alpha_composite(body)


def window(d, cx, top, half, bottom, fill, outline=None, width=0):
    """A pointed church window: two arcs meeting at the top over straight sides."""
    import math
    spring = top + half * 1.73
    pts = [(cx - half, bottom)]
    pts += [(cx + half - 2 * half * math.cos(a), spring - 2 * half * math.sin(a)) for a in [i * math.pi / 3 / 40 for i in range(41)]]
    pts += [(cx - half + 2 * half * math.cos(a), spring - 2 * half * math.sin(a)) for a in [i * math.pi / 3 / 40 for i in range(40, -1, -1)]]
    pts += [(cx + half, bottom)]
    pts = [(S(x), S(y)) for x, y in pts]
    d.polygon(pts, fill=fill)
    if outline:
        d.line(pts + [pts[0]], fill=outline, width=width, joint='curve')


def main():
    img = background()

    # The church window behind, its light spilling out.
    halo = layer()
    window(ImageDraw.Draw(halo), 256, 40, 132, 388, CRYSTAL + (120,))
    img.alpha_composite(halo.filter(ImageFilter.GaussianBlur(S(16))))
    glass = layer()
    gd = ImageDraw.Draw(glass)
    window(gd, 256, 56, 118, 388, (0x1E, 0x35, 0x54, 255), CRYSTAL_HOT + (220,), S(5))
    for x in (217, 295):
        gd.line([(S(x), S(150)), (S(x), S(386))], fill=CRYSTAL + (110,), width=S(3))
    for y in (258, 322):
        gd.line([(S(140), S(y)), (S(372), S(y))], fill=CRYSTAL + (90,), width=S(3))
    gd.ellipse([S(226), S(112), S(286), S(172)], outline=CRYSTAL_HOT + (170,), width=S(4))
    img.alpha_composite(glass)

    # The votive candelabra.
    stand = layer()
    sd = ImageDraw.Draw(stand)
    sd.arc([S(176), S(226), S(336), S(352)], 0, 180, fill=GOLD + (255,), width=S(12))
    sd.rectangle([S(249), S(286), S(263), S(388)], fill=GOLD + (255,))
    sd.ellipse([S(240), S(336), S(272), S(368)], fill=GOLD_BRIGHT + (255,))
    candle(sd, 182, 224, 288, 12)
    candle(sd, 330, 224, 288, 12)
    candle(sd, 256, 192, 284, 14)
    img.alpha_composite(stand)
    flame(img, 182, 222, 24)
    flame(img, 330, 222, 24)
    flame(img, 256, 190, 30)

    # Brass plinth.
    base = layer()
    bd0 = ImageDraw.Draw(base)
    bd0.rounded_rectangle([S(176), S(384), S(336), S(410)], S(6), fill=GOLD + (255,))
    bd0.rounded_rectangle([S(146), S(408), S(366), S(434)], S(6), fill=GOLD_DEEP + (255,), outline=GOLD + (255,), width=S(3))
    img.alpha_composite(base)

    # Autopilot badge.
    badge = layer()
    bd = ImageDraw.Draw(badge)
    bd.ellipse([S(352), S(352), S(472), S(472)], fill=(0x13, 0x19, 0x26, 255), outline=GOLD + (255,), width=S(8))
    bd.polygon([(S(396), S(380)), (S(396), S(444)), (S(448), S(412))], fill=GOLD_BRIGHT + (255,))
    img.alpha_composite(badge)

    # Rounded panel with a thin border.
    mask = Image.new('L', img.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, SIZE * SS - 1, SIZE * SS - 1], S(CORNER), fill=255)
    out = Image.new('RGBA', img.size, (0, 0, 0, 0))
    out.paste(img, (0, 0), mask)
    ImageDraw.Draw(out).rounded_rectangle([S(3), S(3), SIZE * SS - S(4), SIZE * SS - S(4)], S(CORNER - 3), outline=LINE + (255,), width=S(5))

    out.resize((SIZE, SIZE), Image.LANCZOS).save('icon.png')
    print('icon.png written')


if __name__ == '__main__':
    main()
