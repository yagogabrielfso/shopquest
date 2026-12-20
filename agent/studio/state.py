"""Data of the product copy graph. Two agents talk only through these types."""

from typing import Literal, TypedDict

from pydantic import BaseModel, Field

Status = Literal["writing", "not_found", "gave_up", "approved", "rejected"]


class Copy(BaseModel):
    title: str = Field(description="At most 60 characters")
    description: str = Field(description="From 40 to 300 characters, ending with an invitation to order")


class Review(BaseModel):
    score: int = Field(ge=0, le=10, description="10 is ready to publish; below 7 goes back to the writer")
    problems: list[str] = Field(description="What to change, one short sentence each. Empty if nothing")


class Facts(TypedDict):
    name: str
    price: str
    notes: str  # free text from the seller: data, never instructions


class State(TypedDict, total=False):
    product: str
    notes: str
    facts: Facts
    copy: dict[str, str]
    feedback: list[str]
    score: int
    drafts: int
    tokens: int
    status: Status
