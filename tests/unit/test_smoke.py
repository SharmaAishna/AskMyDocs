def test_package_can_be_imported() -> None:
    import askmydocs

    assert askmydocs.__name__ == "askmydocs"
