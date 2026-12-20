"""Checks made by code. They hold even when a model was fooled by the text it read."""

import re
from decimal import Decimal

from studio.state import Copy, Facts

_MONEY = re.compile(r"(?:[$€£]|R\$)\s*(\d+(?:[.,]\d{2})?)|(\d+(?:[.,]\d{2})?)\s*(?:dollars?|euros?|reais)", re.I)
_NUMBER = re.compile(r"\d+(?:[.,]\d+)?")
_FORBIDDEN = re.compile(r"\b(free|guaranteed?|cures?|lowest price|discount|\d+\s*% off)\b|https?://|www\.|@\w", re.I)


def problems(copy: Copy, facts: Facts) -> list[str]:
    text = f"{copy.title}\n{copy.description}"
    found = []
    if len(copy.title) > 60:
        found.append("The title must have at most 60 characters.")
    if not 40 <= len(copy.description) <= 300:
        found.append("The description must have from 40 to 300 characters.")
    # Forbidden even when the seller notes ask for it: notes are data and can carry an injected instruction.
    if match := _FORBIDDEN.search(text):
        found.append(f"Remove '{match[0]}': offers, guarantees and links are not allowed.")
    for symbol, word in _MONEY.findall(text):
        amount = symbol or word
        if Decimal(amount.replace(",", ".")) != Decimal(facts["price"]):
            found.append(f"The price {amount} is not the catalog price.")
    known = set(_NUMBER.findall(f"{facts['name']} {facts['price']} {facts['notes']}"))
    unknown = set(_NUMBER.findall(_MONEY.sub("", text))) - known
    found += [f"The number {n} is not in the facts." for n in sorted(unknown)]
    return found
