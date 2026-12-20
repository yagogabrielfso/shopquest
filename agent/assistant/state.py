"""The graph state: what is saved at every checkpoint. Nodes return only the keys they change."""

from typing import Literal, TypedDict

from pydantic import BaseModel, Field

Status = Literal["not_understood", "rejected", "paid", "declined"]


class WantedItem(BaseModel):
    product: str = Field(description="Product name exactly as it appears in the catalog")
    quantity: int = Field(description="How many units the customer asked for")


class Extraction(BaseModel):
    """What the model returns. It has no price field: the model cannot set one."""

    items: list[WantedItem]


class Product(TypedDict):
    id: str
    name: str
    price: str  # decimal as text: money never goes through a float


class CartLine(TypedDict):
    product_id: str
    name: str
    quantity: int
    unit_price: str


class State(TypedDict, total=False):
    request: str
    catalog: list[Product]
    wanted: list[dict[str, object]]
    cart: list[CartLine]
    total: str
    problems: list[str]
    attempts: int
    order_id: str
    status: Status
