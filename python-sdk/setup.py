from setuptools import setup, find_packages

setup(
    name="pageops-sdk",
    version="1.1.0",
    packages=find_packages(),
    description="PageOps Screenshot API SDK for Python",
    long_description="A Python SDK for interacting with the PageOps Screenshot API",
    long_description_content_type="text/markdown",
    author="PageOps",
    author_email="helpdesk@page-ops.com",
    url="https://app.page-ops.com",
    install_requires=[
        "requests"
    ],
    classifiers=[
        "Programming Language :: Python :: 3",
        "License :: OSI Approved :: MIT License",
        "Operating System :: OS Independent",
    ],
    python_requires=">=3.6",
)